using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Models;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using System.Collections;
using System.ComponentModel;
using System.Windows;

namespace FinTrack.ViewModels.Family
{
    public partial class FamilyInvitationViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private readonly FamilyPushService _familyPushService;

        private readonly Dictionary<string, List<string>> _errors = new();

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _statusMessage = "";

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnEmailChanged(string value)
        {
            var normalized = value?.Trim().ToLower();

            if (normalized != value)
            {
                Email = normalized;
                return;
            }

            ValidateEmail();
        }

        public event Action<bool>? RequestClose;

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(e => e.Value);
            return _errors.ContainsKey(propertyName)
                ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        public FamilyInvitationViewModel()
        {
            _familyPushService = new FamilyPushService();
        }

        [RelayCommand]
        private async Task SendInvitation()
        {
            ValidateEmail();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            var result = await _familyPushService.SendInvitation(Session.CurrentServerFamilyId, Email);

            if (result)
            {
                StatusMessage = "Приглашение отправлено успешно!";
            }
            else
            {
                StatusMessage = "Ошибка приглашения пользователя. Попробуйте позже.";
            }
            
            await Task.Delay(TimeSpan.FromSeconds(5));
            RequestClose?.Invoke(true);
        }

        [RelayCommand]
        private void Cancel()
        {
            RequestClose?.Invoke(false);
        }

        private void AddError(string propertyName, string error)
        {
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();

            if (!_errors[propertyName].Contains(error))
            {
                _errors[propertyName].Add(error);
                OnErrorsChanged(propertyName);
            }
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.ContainsKey(propertyName))
            {
                _errors.Remove(propertyName);
                OnErrorsChanged(propertyName);
            }
        }

        private void ValidateEmail()
        {
            ClearErrors(nameof(Email));
            if (string.IsNullOrWhiteSpace(Email))
            {
                AddError(nameof(Email), "Почта не должна быть пустой.");
                return;
            }
            if (!ValueValidator.CheckStringInRange(Email, 1, 254))
            {
                AddError(nameof(Email), "Длина почты должна быть от 1 до 254 символов.");
                return;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(Email);
            }
            catch
            {
                AddError(nameof(Email), "Некорректный формат почты.");
                return;
            }
        }
    }
}
