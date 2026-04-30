using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Services.Sync.Pull;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using System.Collections;
using System.ComponentModel;
using System.Windows;

namespace FinTrack.ViewModels.Family
{
    public partial class FamilyJoiningViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private readonly FamilyPushService _familyPushService;

        private readonly PushService _pushService;

        private readonly PullService _pullService;

        private readonly Dictionary<string, List<string>> _errors = new();

        [ObservableProperty]
        private string _acceptCode;

        [ObservableProperty]
        private string _statusMessage = "";

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnAcceptCodeChanged(string value)
        {
            ValidateAcceptCode();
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

        public FamilyJoiningViewModel(FinTrackContext context)
        {
            _familyPushService = new FamilyPushService();
            _pushService = new PushService(context);
            _pullService = new PullService(context);
        }

        [RelayCommand]
        private async Task ConfirmInvitation()
        {
            ValidateAcceptCode();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }
            await _pushService.PushAll();
            var result = await _familyPushService.ConfirmInvitation(AcceptCode);

            if (result)
            {
                await _pullService.PullAll();
                StatusMessage = "Вы успешно добавлены в семью!";
            }
            else
            {
                StatusMessage = "Ошибка присоединения к семье. Попробуйте позже.";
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

        private void ValidateAcceptCode()
        {
            ClearErrors(nameof(AcceptCode));
            if (!ValueValidator.CheckCodeInInt(AcceptCode))
            {
                AddError(nameof(AcceptCode), "Код подтверждения состоит из 6 цифр.");
                return;
            }
        }

    }
}
