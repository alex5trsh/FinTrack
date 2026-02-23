using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services;
using FinTrackLibrary.DTO;
using FinTrackLibrary.Services;
using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class RegisterViewModel: ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly User _user;

        private readonly Dictionary<string, List<string>> _errors = new();

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _surname;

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

        partial void OnSurnameChanged(string value)
        {
            ValidateSurname();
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
        }

        [RelayCommand]
        private async Task Register()
        {
            ValidateName();
            ValidateSurname();
            ValidatePassword();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (!NetworkHelper.IsInternetAvailable())
            {
                MessageBox.Show("Для регистрации необходим доступ к интернету");
                return;
            }

            var client = new HttpClient();
            //TODO: CHANGE LOCAL HOST
            client.BaseAddress = new Uri("http://localhost:5223/");

            var request = new AuthRequest
            {
                Name = _user.Name,
                Surname = _user.Surname,
                Password = Password
            };

            var response = await client.PostAsJsonAsync("api/auth/register", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка: {error}");
                return;
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            _user.ServerId = result.Id;
            _user.DateOfRegistration = result.DateOfRegistration;
            _user.LastSync = DateTime.Now;
            //_user.PasswordHash = PasswordHelper.HashPassword(_user.PasswordHash);

            _context.Users.Add(_user);
            await _context.SaveChangesAsync();
            RequestClose?.Invoke(true);
            _context.Dispose();           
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

        private void ValidateSurname()
        {
            ClearErrors(nameof(Surname));
            if (string.IsNullOrWhiteSpace(Surname))
            {
                AddError(nameof(Surname), "Фамилия не должна быть пустой.");
                return;
            }
            else if (!ValueValidator.CheckStringInRange(Surname, 1, 50))
            {
                AddError(nameof(Surname), "Длина фамилии должна быть от 1 до 50 символов.");
                return;
            }
            _user.Surname = Surname;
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
