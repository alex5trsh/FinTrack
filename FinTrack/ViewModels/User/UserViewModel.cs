using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Infrastructure;
using FinTrack.Services.Validation;
using FinTrackLibrary.DTO;
using FinTrackLibrary.DTO.User;
using FinTrackLibrary.Services;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class UserViewModel:ObservableObject, INotifyDataErrorInfo
    {
        private readonly User _user;

        private readonly User _oldUser;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly HttpClient _client;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _surname;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private DateTime _dateOfRegistration;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButton;

        [ObservableProperty]
        private bool _isVisiblePassword;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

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
            _user = new User();     
            _oldUser = context.Users.First(o => o.Id == Session.CurrentUserId);
            _user.CopyUser(_oldUser);
            Name = _user.Name;
            Email = _user.Email;
            DateOfRegistration = _oldUser.DateOfRegistration.Date;
            SetAccessControl(false);
        }

        [RelayCommand]
        private async Task EditData()
        {
            if(! await NetworkHelper.IsInternetAvailable())
            {
                string messageBoxText = "Для изменения данных пользователя необходимо подключение к интернету.";
                string caption = "Нет подключения к интернету";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Warning;
                MessageBox.Show(messageBoxText, caption, button, icon);
                return;
            }
            SetAccessControl(true);
        }

        [RelayCommand]
        private async Task EditPassword()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                string messageBoxText = "Для изменения пароля пользователя необходимо подключение к интернету.";
                string caption = "Нет подключения к интернету";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Warning;
                MessageBox.Show(messageBoxText, caption, button, icon);
                return;
            }
            _isPasswordEdit = true;
            SetAccessControl(true);
        }


        [RelayCommand]
        private async Task Save()
        {
            if (_isPasswordEdit)
            {
                ValidatePassword();
            }
            else
            {
                ValidateName();
                ValidateEmail();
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

            if (await NetworkHelper.IsInternetAvailable())
            {
                var dto = new UserDTO
                {
                    ServerId = _oldUser.ServerId,
                    Name = _oldUser.Name,
                    Email = _oldUser.Email,
                    Password = _isPasswordEdit ? Password : null
                };

                await _client.PutAsJsonAsync($"api/user/{_oldUser.ServerId}", dto);
            }

            context.Dispose();

            SetAccessControl(false);
            _isPasswordEdit = false;
        }

        [RelayCommand]
        private void Cancel()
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
                SetAccessControl(false);
                _isPasswordEdit = false;
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                string messageBoxTextNoInternet = "Для удаления пользователя из системы необходимо подключение к интернету.";
                string captionNoInternet = "Нет подключения к интернету";
                MessageBoxButton buttonNoInternet = MessageBoxButton.OK;
                MessageBoxImage iconNoInternet = MessageBoxImage.Warning;
                MessageBox.Show(messageBoxTextNoInternet, captionNoInternet, buttonNoInternet, iconNoInternet);
                return;
            }

            string messageBoxText = "Вы уверены, что хотите удалить свою учетную запись? \nВсе ваши данные будут навсегда удалены, и " +
                "вы больше не сможете получить к ним доступ.";
            string caption = "Удаление учетной записи";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                var deleteResponse = await _client.DeleteAsync($"api/user/{Session.CurrentServerUserId}");
                if (deleteResponse.IsSuccessStatusCode)
                {
                    using var context = new FinTrackContext();
                    var reminders = context.Reminders.Where(o => o.UserId == Session.CurrentUserId).ToList();
                    context.Reminders.RemoveRange(reminders);

                    var budgets = context.Budgets.Where(o => o.UserId == Session.CurrentUserId).ToList();
                    context.Budgets.RemoveRange(budgets);

                    var financialGoals = context.FinancialGoals.Where(o => o.UserId == Session.CurrentUserId).ToList();
                    context.FinancialGoals.RemoveRange(financialGoals);

                    var operations = context.Operations.Where(o => o.UserId == Session.CurrentUserId).ToList();
                    context.Operations.RemoveRange(operations);

                    var categories = context.Categories.Where(o => o.UserId == Session.CurrentUserId).ToList();
                    context.Categories.RemoveRange(categories);

                    var accounts = context.Accounts.Where(o => o.UserId == Session.CurrentUserId).ToList();
                    context.Accounts.RemoveRange(accounts);

                    var user = context.Users.First(o => o.Id == Session.CurrentUserId);
                    context.Users.Remove(user);

                    context.SaveChanges();
                    context.Dispose();

                    Session.Loogout();
                    LogoutRequested?.Invoke();
                }                             
            }
        }

        private void SetAccessControl(bool isEdit)
        {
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
            PasswordError = null;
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
