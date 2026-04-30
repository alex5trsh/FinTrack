using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Infrastructure;
using FinTrack.Services.Sync.Pull;
using FinTrack.Services.Sync.Push;
using FinTrack.Views.Family;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class FamilyViewModel : ObservableObject
    {
        private readonly FamilyPushService _familyPushService;

        private readonly PullService _pullService;

        private int _countMembers => FamilyMembers.Count;

        [ObservableProperty]
        private Account _selectedFamilyMember;

        [ObservableProperty]
        private bool _isVisibleInviteButton;

        [ObservableProperty]
        private bool _isVisibleJoinButton;

        [ObservableProperty]
        private bool _isVisibleLeaveButton;

        [ObservableProperty]
        private bool _hasInternet = true;

        public bool IsAdmin => Session.CurrentIsAdmin;
        public int CurrentUserFamilyMemberId => Session.CurrentFamilyMemberId;

        public ObservableCollection<FamilyMember> FamilyMembers { get; } = new ObservableCollection<FamilyMember>();

        public FamilyViewModel()
        {
            _familyPushService = new FamilyPushService();
            var context = new FinTrackContext();
            _pullService = new PullService(context);
            LoadFamilyMembers();
            SetAccessControl();
        }

        [RelayCommand]
        private void InviteToFamily()
        {
            var familyInvitationWindow = new FamilyInvitationWindow();

            if (familyInvitationWindow.ShowDialog() == true)
            {
                LoadFamilyMembers();
            }
        }

        [RelayCommand]
        public async Task JoinFamily()
        {
            using var context = new FinTrackContext();
            var familyJoiningWindow = new FamilyJoiningWindow(context);

            if (familyJoiningWindow.ShowDialog() == true)
            {
                LoadFamilyMembers();
                await SetAccessControl();
            }
        }
        
        [RelayCommand]
        private async Task LeaveFamily()
        {
            string messageBoxText = $"Вы хотите покинуть семью? Отменить это действие будет невозможно.";
            string caption = "Выход из семьи";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if (!await _familyPushService.LeaveFamily(Session.CurrentServerUserId))
                    return;

                await  _pullService.PullAll();
                LoadFamilyMembers();
                await SetAccessControl();
            }    
        }

        [RelayCommand]
        private async Task RemoveFromFamily(FamilyMember member)
        {
            string messageBoxText = $"Вы хотите удалить {member.User.Name} из семьи? Отменить это действие будет невозможно.";
            string caption = "Удаление из семьи";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if (member != null && member.Id != Session.CurrentUserId)
                {
                    if (!await _familyPushService.RemoveFromFamily(member.ServerUserId, Session.CurrentServerUserId))
                        return;

                    await _pullService.PullAll();
                    LoadFamilyMembers();
                    await SetAccessControl();
                }
            }
        }

        private void LoadFamilyMembers()
        {
            using var context = new FinTrackContext();

            FamilyMembers.Clear();

            var members = context.FamilyMembers
                .Include(x => x.User)
                .Where(c => c.FamilyId == Session.CurrentFamilyId)
                .ToList();
            foreach (var m in members)
            {
                FamilyMembers.Add(m);
            }
        }

        private async Task SetAccessControl()
        {
            if (!await NetworkHelper.IsInternetAvailable())
            {
                IsVisibleLeaveButton = false;
                IsVisibleInviteButton = false;
                IsVisibleJoinButton = false;
                HasInternet = false;
                return;
            }

            if(!Session.IsEmailConfirmed)
            {
                IsVisibleLeaveButton = false;
                IsVisibleInviteButton = false;
                IsVisibleJoinButton = false;
                return;
            }

            if (!Session.CurrentIsAdmin)
            {
                IsVisibleLeaveButton = true;
                IsVisibleInviteButton = false;
                IsVisibleJoinButton = false;
            }
            else
            {
                IsVisibleLeaveButton = false;
                IsVisibleInviteButton = true;
                if (_countMembers > 1)
                {
                    IsVisibleJoinButton = false;
                }
                else
                {
                    IsVisibleJoinButton = true;
                }
            }
            HasInternet = true;
        }
    }
}
