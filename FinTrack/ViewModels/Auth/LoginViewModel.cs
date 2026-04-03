using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Auth;
using FinTrack.Services.Infrastructure;
using FinTrack.Services.Sync;
using FinTrack.Services.Sync.Pull;
using FinTrack.Services.Validation;
using FinTrack.Views;
using FinTrackLibrary.Services;
using System.Collections;
using System.ComponentModel;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class LoginViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly User _user;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly AuthService _authService;

        private readonly SyncService _syncService;

        private readonly InitialPullService _initialSyncService;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string? _passwordError;

        private bool _isFirstLogin = false;

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnNameChanged(string value)
        {
            ValidateName();
        }

        partial void OnEmailChanged(string value)
        {
            ValidateEmail();
        }

        partial void OnPasswordChanged(string value)
        {
            ValidatePassword();
        }

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(e => e.Value);
            return _errors.ContainsKey(propertyName)
                ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        public LoginViewModel()
        {
            _context = new FinTrackContext();
            _user = new User();
            _authService = new AuthService (_context);
            _syncService = new SyncService(_context);
            _initialSyncService = new InitialPullService(_context);
        }

        [RelayCommand]
        private async Task Login()
        {
            //ValidateName();
            //ValidateSurname();
            //ValidatePassword();

            //if (HasErrors)
            //{
            //    MessageBox.Show("Проверьте ошибки перед сохранением.");
            //    return;
            //}

            _user.Name = "Александра";
            _user.PasswordHash = "12345678";
            Password = "12345678";

            if (await NetworkHelper.IsInternetAvailable())
            {
                var result =await _authService.LoginAsync(_user, Password);
                if(result == null)
                {
                    MessageBox.Show("Произошла ошибка. Попробуйте позже.");
                    return;
                }

                var localUser = _context.Users.FirstOrDefault(u => u.ServerId == result.Id);
                if (localUser == null)
                {
                    _isFirstLogin = true;

                    localUser = new User
                    {
                        ServerId = result.Id,
                        Name = _user.Name,
                        Email = _user.Email,
                        PasswordHash = _user.PasswordHash,
                        DateOfRegistration = DateTime.UtcNow,
                        //UpdatedAt = result.UpdatedAt,
                        // CreatedAt = result.CreatedAt

                    };
                    _context.Users.Add(localUser);
                }

                await _context.SaveChangesAsync();
                
                CreateSession(localUser);
                if(_isFirstLogin)
                {
                    await _initialSyncService.PullAllAsync();
                }
                else
                {
                    await _syncService.SyncAll();
                }
                _context.Dispose();
                OpenMainWindow();
            }
            else
            {
                var user = _context.Users.FirstOrDefault(u => u.Name == Name && u.Email == Email);

                if (user != null && PasswordHelper.VerifyPassword(Password, user.PasswordHash))
                {
                    CreateSession(user);
                    OpenMainWindow();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден в системе.");
                }
            }
        }

        private void OpenMainWindow()
        {
            var mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Application.Current.Windows.OfType<LoginWindow>().First().Close();
        }

        private void CreateSession(User user)
        {
            Session.CurrentUserId = user.Id;
            Session.CurrentServerUserId = user.ServerId;
            Session.CurrentUserDateOfRegistration = user.DateOfRegistration;
            Session.LastSync = user.LastSync;
        }

        [RelayCommand]
        private void OpenRegisterWindow()
        {
            var registerWindow = new RegisterWindow();

            if( registerWindow.ShowDialog() == true)
            {
                MessageBox.Show("Регистрация прошла успешно! Теперь можно войти.");
            }
        }

        [RelayCommand]
        private void OpenRecoverPasswordWindow()
        {
            //var recoverPasswordWindow = new RecoverPasswordWindow();

            //if (recoverPasswordWindow.ShowDialog() == true)
            //{
            MessageBox.Show("Пароль восстановлен, теперь можно войти.");
            //}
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
            //_user.PasswordHash = Password;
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