using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Auth;
using FinTrack.Services.Infrastructure;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using FinTrack.Views;
using FinTrackLibrary.Services;
using System.Collections;
using System.ComponentModel;
using System.Windows;


namespace FinTrack.ViewModels
{
    public partial class RegisterViewModel: ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly User _user;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly AuthService _authService;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string? _passwordError;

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

        public RegisterViewModel()
        {
            _context = new FinTrackContext();
            _user = new User();
            _authService = new AuthService();
        }

        [RelayCommand]
        private async Task Register()
        {
            ValidateName();
            ValidateEmail();
            ValidatePassword();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (!await NetworkHelper.IsInternetAvailable())
            {
                MessageBox.Show("Для регистрации необходим доступ к интернету");
                return;
            }

            var userPushService = new UserPushService();
            var isEmailExist = await userPushService.CheckEmailAsync(_user.Email);
            if (isEmailExist)
            {
                MessageBox.Show("Эта почта уже используется.");
                return;
            }

            var result = await _authService.RegisterAsync(_user, Password);
            if (result == null)
            {
                MessageBox.Show("Произошла ошибка. Попробуйте позже.");
                return;
            }

            _user.ServerId = result.Id;
            _user.CreatedAt = result.CreatedAt;
            _user.UpdatedAt = result.UpdatedAt;
            _user.IsEmailConfirmed = result.IsEmailConfirmed;
            _context.Users.Add(_user);
            await _context.SaveChangesAsync();

            var family = new Models.Family(result.Family.ServerId, result.Family.CreatedAt);
            _context.Families.Add(family);
            await _context.SaveChangesAsync();

            var familyMember = new FamilyMember(result.FamilyMember.ServerId,_user.Id,
                result.FamilyMember.ServerUserId, family.Id, result.FamilyMember.ServerFamilyId,
                result.FamilyMember.IsAdmin, result.FamilyMember.CreatedAt, result.FamilyMember.UpdatedAt);
            _context.FamilyMembers.Add(familyMember);
            await _context.SaveChangesAsync();

            var emailConfirmationWindow = new EmailConfirmationWindow(_user);

            if (emailConfirmationWindow.ShowDialog() == true)
            {
                RequestClose?.Invoke(true);
                _context.Dispose();
            }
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
