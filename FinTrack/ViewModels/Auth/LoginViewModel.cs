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

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly AuthService _authService;

        private readonly SyncService _syncService;

        private readonly InitialPullService _initialSyncService;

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
            _authService = new AuthService ();
            _syncService = new SyncService(_context);
            _initialSyncService = new InitialPullService(_context);
        }

        [RelayCommand]
        private async Task Login()
        {
            ValidateEmail();
            ValidatePassword();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (await NetworkHelper.IsInternetAvailable())
            {
                var result =await _authService.LoginAsync(Email, Password);
                if(result == null)
                {
                    MessageBox.Show("Произошла ошибка. Попробуйте позже.");
                    return;
                }

                var localUser = _context.Users.FirstOrDefault(u => u.ServerId == result.Id);
                Models.Family family;
                FamilyMember familyMember;
                if (localUser == null)
                {
                    _isFirstLogin = true;

                    localUser = new User
                    {
                        ServerId = result.Id,
                        Name = result.Name,
                        Email = Email,
                        PasswordHash = PasswordHelper.HashPassword(Password),
                        UpdatedAt = result.UpdatedAt,
                        CreatedAt = result.CreatedAt

                    };
                    _context.Users.Add(localUser);
                    await _context.SaveChangesAsync();

                    family = new Models.Family(result.Family.ServerId, result.Family.CreatedAt);
                    _context.Families.Add(family);
                    await _context.SaveChangesAsync();

                    familyMember = new FamilyMember(result.FamilyMember.ServerId, localUser.Id,
                        result.FamilyMember.ServerUserId, family.Id, result.FamilyMember.ServerFamilyId,
                        result.FamilyMember.IsAdmin, result.FamilyMember.CreatedAt,
                        result.FamilyMember.UpdatedAt);
                    _context.FamilyMembers.Add(familyMember);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    familyMember = _context.FamilyMembers.FirstOrDefault(u => u.UserId == localUser.Id);
                    family = _context.Families.FirstOrDefault(u => u.Id == familyMember.FamilyId);
                }

                Session.CreateSession(localUser, family, familyMember);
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
                var user = _context.Users.FirstOrDefault(u => u.Email == Email);                

                if (user != null && PasswordHelper.VerifyPassword(Password, user.PasswordHash))
                {
                    var familyMember = _context.FamilyMembers.FirstOrDefault(u => u.UserId == user.Id);
                    var family = _context.Families.FirstOrDefault(u => u.Id == familyMember.FamilyId);
                    Session.CreateSession(user, family, familyMember);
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
            //MessageBox.Show("Пароль восстановлен, теперь можно войти.");
            //}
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