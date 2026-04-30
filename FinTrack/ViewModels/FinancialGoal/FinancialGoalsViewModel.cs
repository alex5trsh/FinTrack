using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Views;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace FinTrack.ViewModels
{
    public partial class FinancialGoalsViewModel: ObservableObject
    {
        [ObservableProperty]
        private FinancialGoal _selectedFinancialGoal;

        [ObservableProperty]
        private string _findFinancialGoal;

        [ObservableProperty]
        private string _selectedStatusFilter = "All";

        [ObservableProperty]
        private DateTime _dateOfStartFilter = Session.CurrentUserCreatedAt;

        [ObservableProperty]
        private DateTime _dateOfEndFilter = DateTime.Today.AddYears(1);

        [ObservableProperty]
        private string _minSumFilter;

        [ObservableProperty]
        private string _maxSumFilter;

        [ObservableProperty]
        private bool _filterByAlphabet;

        [ObservableProperty]
        private FamilyMember _selectedFamilyMemberFilter;

        partial void OnFindFinancialGoalChanged(string value) => ApplyFilter();

        partial void OnSelectedStatusFilterChanged(string value) => ApplyFilter();

        partial void OnDateOfStartFilterChanged(DateTime value) => ApplyFilter();

        partial void OnDateOfEndFilterChanged(DateTime value) => ApplyFilter();

        partial void OnMinSumFilterChanged(string value) => ApplyFilter();

        partial void OnMaxSumFilterChanged(string value) => ApplyFilter();

        partial void OnFilterByAlphabetChanged(bool value) => ApplyFilter();

        partial void OnSelectedFamilyMemberFilterChanged(FamilyMember value) => ApplyFilter();

        public ObservableCollection<FinancialGoal> FinancialGoals { get; } = new ObservableCollection<FinancialGoal>();

        public ObservableCollection<FamilyMember> FamilyMembers { get; } = new ObservableCollection<FamilyMember>();

        public FinancialGoalsViewModel()
        {
            LoadFinancialGoals();
            LoadFilterCollections();
        }

        [RelayCommand]
        public void EditFinancialGoal()
        {
            if (SelectedFinancialGoal == null)
            {
                return;
            }
            var financialGoalEditorWindow = new FinancialGoalEditorWindow(SelectedFinancialGoal);

            if (financialGoalEditorWindow.ShowDialog() == true)
            {
                LoadFinancialGoals();
            }
        }

        [RelayCommand]
        private void AddFinancialGoal()
        {
            var financialGoalEditorWindow = new FinancialGoalEditorWindow(null);

            if (financialGoalEditorWindow.ShowDialog() == true)
            {
                LoadFinancialGoals();
            }
        }

        private void LoadFinancialGoals()
        {
            using var context = new FinTrackContext();
            FinancialGoals.Clear();
            var financialGoals = context.FinancialGoals
                .Include(r => r.Account)
                .Include(a => a.FamilyMember)
                .ThenInclude(fm => fm.User)
                .Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId 
                && c.SyncState != SyncState.Deleted)
                .ToList();

            var sortedFinancialGoals= financialGoals
                .OrderBy(r =>
                {
                    if (r.Status == Status.InProcess)
                        return 0;
                    if (r.Status == Status.Paused)
                        return 1;
                    if (r.Status == Status.Canceled)
                        return 2;
                    return 3;
                })
                .ThenByDescending(r => r.Sum)
                .ToList();

            foreach (var financialGoal in sortedFinancialGoals)
            {
                FinancialGoals.Add(financialGoal);
            }
        }

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.FinancialGoals
                .Include(a => a.FamilyMember)
                .ThenInclude(fm => fm.User)
                .Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId
                && c.SyncState != SyncState.Deleted).AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindFinancialGoal))
            {
                query = query.Where(c =>  c.Name.Contains(FindFinancialGoal));
            }

            switch (SelectedStatusFilter)
            {
                case "Achieved":
                    query = query.Where(c => c.Status == Status.Achieved);
                    break;
                case "InProccess":
                    query = query.Where(c => c.Status == Status.InProcess);
                    break;
                case "Paused":
                    query = query.Where(c => c.Status == Status.Paused);
                    break;
                case "Cancelled":
                    query = query.Where(c => c.Status == Status.Canceled);
                    break;
            }

            if (DateOfStartFilter != default || DateOfEndFilter != default)
            {
                var start = DateOfStartFilter == default
                    ? DateTime.MinValue
                    : DateOfStartFilter.Date;
                var end = DateOfEndFilter == default
                    ? DateTime.MinValue
                    : DateOfEndFilter.Date;
                query = query.Where(c => c.DateOfStart.Date <= end && c.DateOfEnd.Date >= start);
            }

            if (decimal.TryParse(MinSumFilter, out decimal MinSumDecimal))
            {
                query = query.Where(c => c.Sum >= MinSumDecimal);
            }

            if (decimal.TryParse(MaxSumFilter, out decimal MaxSumDecimal))
            {
                query = query.Where(c => c.Sum <= MaxSumDecimal);
            }

            if (FilterByAlphabet)
                query = query.OrderBy(c => c.Name);

            if (SelectedFamilyMemberFilter != null && SelectedFamilyMemberFilter.Id != 0)
            {
                query = query.Where(c => c.FamilyMemberId == SelectedFamilyMemberFilter.Id);
            }

            var filteredFinancialGoals = query
                .Include(r => r.Account)
                .ToList();

            var sortedFinancialGoals = filteredFinancialGoals
                .OrderByDescending(r => r.Status == Status.InProcess)
                .ThenByDescending(r => r.Sum)
                .ToList();

            FinancialGoals.Clear();
            foreach (var financialGoal in sortedFinancialGoals)
                FinancialGoals.Add(financialGoal);
        }

        private void LoadFilterCollections()
        {
            using var context = new FinTrackContext();

            FamilyMembers.Clear();
            var noUser = new User { Name = "Все члены семьи" };
            var noFamilyMember = new FamilyMember { User = noUser };
            FamilyMembers.Add(noFamilyMember);
            var familyMembers = context.FamilyMembers.Include(a => a.User)
                .Where(c => c.FamilyId == Session.CurrentFamilyId).ToList();
            foreach (var familyMember in familyMembers)
            {
                FamilyMembers.Add(familyMember);
            }

            SelectedFamilyMemberFilter = noFamilyMember;
        }
    }
}
