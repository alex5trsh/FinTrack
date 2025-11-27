using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace FinTrack.ViewModels
{
    public partial class AccountEditorViewModel:ObservableObject
    {
        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private TypeAccount _type;

        [ObservableProperty]
        private decimal _currentBalance;

        [ObservableProperty]
        private bool _isActive;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButtons;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _isReadOnlyBalanceTextBox;

        [ObservableProperty]
        private bool _isEnabledType;

        [ObservableProperty]
        private bool _isVisibleActivityAccount;

        [ObservableProperty]
        private bool _isEnabledActivityAccount;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        private readonly Account _account;

        private readonly FinTrackContext _context;

        public Array TypeAccounts => Enum.GetValues(typeof(TypeAccount));

        public event Action<bool>? RequestClose;

        public AccountEditorViewModel(Account? account)
        {
            _context = new FinTrackContext();
            if (account == null)
            {
                _account = new Account();
                ChangeAccessFields(false);
                IsVisibleEditButtons = false;
                IsVisibleSaveButtons = true;
                IsVisibleActivityAccount = false;
                IsReadOnlyBalanceTextBox = false;
                NameWork = "Добавление нового счета";
            }
            else
            {
                _account = _context.Accounts.First(c => c.Id == account.Id);
                Name = account.Name;
                Type = account.Type;
                CurrentBalance = account.CurrentBalance;
                IsActive= account.IsActive;
                ChangeAccessFields(true);
                IsVisibleEditButtons = true;
                IsVisibleSaveButtons = false;
                IsVisibleActivityAccount = true;
                IsReadOnlyBalanceTextBox = true;
                NameWork = "Редактирование счета";
            }

        }

        [RelayCommand]
        private void Edit()
        {
            _isEditMode = true;
            ChangeAccessFields(false);
            IsVisibleEditButtons = true;
            IsVisibleSaveButtons = true;

        }

        [RelayCommand]
        private void Delete()
        {
            string messageBoxText = "Счет будет безвозвратно удален. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if (_account != null)
                {
                    _context.Accounts.Remove(_account);
                    _context.SaveChanges();
                    RequestClose?.Invoke(true);
                }
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (Name != null && CurrentBalance >=0)
            {

                if (_isEditMode)
                {
                    if (_account.Name != Name)
                    {
                        _account.Name = Name;
                    }
                    if (_account.Type != Type)
                    {
                        _account.Type = Type;
                    }
                    if (_account.CurrentBalance != CurrentBalance)
                    {
                        _account.CurrentBalance = CurrentBalance;
                    }
                    if (_account.IsActive != IsActive)
                    {
                        _account.IsActive = IsActive;
                    }
                    _context.Accounts.Update(_account);
                }
                else
                {
                    var account = _context.Accounts.FirstOrDefault(u => u.Name == Name && u.Type == Type);

                    if (account != null)
                    {
                        MessageBox.Show("Такой счет уже существует.");
                        return;
                    }
                    else
                    {
                        var newAccount = new Account(Session.CurrentUser.Id, Name, Type, CurrentBalance);
                        _context.Accounts.Add(newAccount);
                    }
                }
                _context.SaveChanges();
                RequestClose?.Invoke(true);
            }
            else
            {
                MessageBox.Show("Заполните все поля!");
            }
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
                RequestClose?.Invoke(false);
            }
        }

        private void ChangeAccessFields(bool value)
        {
            IsReadOnlyTextBox = value;
            IsEnabledType = !value;
            IsEnabledActivityAccount = !value;
        }
    }
}
