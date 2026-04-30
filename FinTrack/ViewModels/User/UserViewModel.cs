using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services;
using FinTrack.Services.Core.User;
using FinTrack.Services.Infrastructure;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using FinTrackLibrary.Services;
using System.Collections;
using System.ComponentModel;
using System.Net.Http;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class UserViewModel:ObservableObject, INotifyDataErrorInfo
    {
        private readonly User _user;

        private readonly User _oldUser;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly HttpClient _client;

        private readonly UserPushService _userPushService;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private DateTime _createdAt;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButton;

        [ObservableProperty]
        private bool _isVisiblePassword;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _internetNotAvailableTextVisibility;

        [ObservableProperty]
        private string? _passwordError;

        private bool _isPasswordEdit;

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnNameChanged(string value)
        {
            ValidateName();
        }

        partial void OnPasswordChanged(string value)
        {
            ValidatePassword();
        }

        partial void OnEmailChanged(string value)
        {
            ValidateEmail();
        }

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public event Action? LogoutRequested;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(e => e.Value);
            return _errors.ContainsKey(propertyName)
                ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        public UserViewModel()
        {
            using var context = new FinTrackContext();
            _client = App.HttpClient;
            _userPushService = new UserPushService();
            _user = new User();     
            _oldUser = context.Users.First(o => o.Id == Session.CurrentUserId);
            _user.CopyUser(_oldUser);
            Name = _user.Name;
            Email = _user.Email;
            CreatedAt = _oldUser.CreatedAt.Date;
            SetAccessControl(false);
        }

        [RelayCommand]
        private async Task EditData()
        {
            if(! await NetworkHelper.IsInternetAvailable())
            {
                return;
            }
            SetAccessControl(true);
        }

        [RelayCommand]
        private async Task EditPassword()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                return;
            }
            _isPasswordEdit = true;
            SetAccessControl(true);
        }


        [RelayCommand]
        private async Task Save()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                return;
            }

            if (_isPasswordEdit)
            {
                ValidatePassword();
            }
            else
            {
                ValidateName();
                ValidateEmail();
                var isEmailExist = await _userPushService.CheckEmailAsync(_user.Email);
                if (isEmailExist)
                {
                    MessageBox.Show("Эта почта уже используется.");
                    return;
                }
            }

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            using var context = new FinTrackContext();
            _oldUser.CopyUser(_user);
            context.Users.Update(_oldUser);
            await context.SaveChangesAsync();

            await _userPushService.UpdateUser(_oldUser, Password, _isPasswordEdit);

            context.Dispose();

            await SetAccessControl(false);
            _isPasswordEdit = false;
        }

        [RelayCommand]
        private async Task Cancel()
        {
            string messageBoxText = "При отмене все введенные изменения не будут сохранены. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                Name = _oldUser.Name;
                Email = _oldUser.Email;
                await SetAccessControl(false);
                _isPasswordEdit = false;
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                return;
            }
            var context = new FinTrackContext();
            var familyMembers = context.FamilyMembers.Where(x => x.FamilyId == Session.CurrentFamilyId).Count();
            if (familyMembers > 1)
            {
                MessageBox.Show("Вы не можете удалить свой аккаунт, поскольку вы не одни в семье.");
                return;
            }

            string messageBoxText = "Вы уверены, что хотите удалить свою учетную запись? \nВсе ваши данные будут навсегда удалены, и " +
                "вы больше не сможете получить к ним доступ.";
            string caption = "Удаление учетной записи";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult message;

            message = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (message == MessageBoxResult.Yes)
            {
                var result = await _userPushService.DeleteUser();
                if (!result)
                {
                    MessageBox.Show("Не удалось удалить пользователя");
                    return;
                }
                var userService = new UserService();
                if (userService.DeleteUser())
                {
                    Session.Loogout();
                    LogoutRequested?.Invoke();
                }
            }
        }

        private async Task SetAccessControl(bool isEdit)
        {
            if (!await NetworkHelper.IsInternetAvailable())
            {
                IsVisibleEditButton = false;
                IsVisibleSaveButtons = false;
                IsVisiblePassword = false;
                IsReadOnlyTextBox = false;
                InternetNotAvailableTextVisibility = true;
                return;
            }

            IsVisibleEditButton = !isEdit;
            IsVisibleSaveButtons = isEdit;
            if (_isPasswordEdit)
            {
                IsVisiblePassword = isEdit;
            }
            else
            {
                IsReadOnlyTextBox = !isEdit;
            }
            InternetNotAvailableTextVisibility = false;
        }

        private void ValidateName()
        {
            ClearErrors(nameof(Name));
            if (string.IsNullOrWhiteSpace(Name))
            {
                AddError(nameof(Name), "Имя не должно быть пустым.");
                return;
            }
            else if (!ValueValidator.CheckStringInRange(Name, 1, 50))
            {
                AddError(nameof(Name), "Длина имени должна быть от 1 до 50 символов.");
                return;
            }
            _user.Name = Name;
        }

        private void ValidatePassword()
        {
            ClearErrors(nameof(Password));
            PasswordError = null;
            if (string.IsNullOrWhiteSpace(Password))
            {
                AddError(nameof(Password), "Пароль не должен быть пустым.");
                PasswordError = "Пароль не должен быть пустым.";
                return;
            }
            else if (!ValueValidator.CheckStringInRange(Password, 8, 50))
            {
                AddError(nameof(Password), "Длина пароля должна быть от 8 до 50 символов.");
                PasswordError = "Длина пароля должна быть от 8 до 50 символов.";
                return;
            }
            _user.PasswordHash = PasswordHelper.HashPassword(Password);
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

    }
}
