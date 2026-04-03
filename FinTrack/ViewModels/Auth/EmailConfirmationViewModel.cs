using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Auth;
using FinTrack.Services.Validation;
using FinTrack.UI;
using System.Collections;
using System.ComponentModel;
using System.Windows;

namespace FinTrack.ViewModels.Auth
{
    public partial class EmailConfirmationViewModel: ObservableObject, INotifyDataErrorInfo
    {
        private readonly AuthService _authService;

        private readonly User _user;

        private readonly Dictionary<string, List<string>> _errors = new();

        [ObservableProperty]
        private string _mainText;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private bool _isVisibleMainButtons;

        [ObservableProperty]
        private bool _isVisibleChangeEmailPanel;

        private CancellationTokenSource _cts;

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
            OnPropertyChanged(nameof(MaskedEmail));
        }

        public string MaskedEmail => EmailMasker.MaskEmail(_user.Email);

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

        public EmailConfirmationViewModel(AuthService authService, User user)
        {
            _user = user;
            _authService = authService;
            ChangeVisible(true);
            MainText = $"Мы отправили письмо на почту {MaskedEmail}." +
                $"\nПерейдите по ссылке для подтверждения";
        }


        [RelayCommand]
        private async Task Resend()
        {
            var isSend = await _authService.ResendConfirmationAsync(_user);
            if (isSend)
            {
                MainText = $"Пиьсмо было повторно отправлено на почту {MaskedEmail}." +
                    $"\nПерейдите по ссылке для подтверждения";
            }
            else
            {
                MessageBox.Show("Ошибка отправки письма.");
            }
        }

        [RelayCommand]
        private async Task ChangeEmail()
        {
            ValidateEmail();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            ChangeVisible(false);

            var result = await _authService.ChangeEmailAsync(_user);            

            if (result != null)
            {
                using var context = new FinTrackContext();
                _user.IsEmailConfirmed = result.IsEmailConfirmed;
                _user.UpdatedAt = result.UpdatedAt;
                context.Users.Update(_user);
                await context.SaveChangesAsync();
                MainText = $"Мы отправили письмо на почту {MaskedEmail}." +
                    $"\nПерейдите по ссылке для подтверждения";
                ChangeVisible(true);
            }
            else
            {
                MessageBox.Show("Ошибка обновления почты.");
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            MainText = $"Мы отправили письмо на почту {MaskedEmail}." +
                $"\nПерейдите по ссылке для подтверждения";
            ChangeVisible(true);
        }

        [RelayCommand]
        private void ShowChangeEmailPanel()
        {
            ChangeVisible(false);
            MainText = "Введите почту:";
        }

        public async Task CheckConfirmation()
        {
            _cts = new CancellationTokenSource();

            while (!_cts.Token.IsCancellationRequested)
            {
                var result = await _authService.CheckConfirmationAsync(_user.ServerId);

                if (result != null && result.IsEmailConfirmed)
                {
                    using var context = new FinTrackContext();
                    _user.IsEmailConfirmed = result.IsEmailConfirmed;
                    _user.UpdatedAt = result.UpdatedAt;
                    context.Users.Update(_user);
                    await context.SaveChangesAsync();

                    RequestClose?.Invoke(true);
                    break;
                }

                await Task.Delay(TimeSpan.FromSeconds(5), _cts.Token);
            }
        }


        private void ChangeVisible(bool isMainVisible)
        {
            IsVisibleMainButtons = isMainVisible;
            IsVisibleChangeEmailPanel = !isMainVisible;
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

            _user.Email = Email;

        }
    }
}
