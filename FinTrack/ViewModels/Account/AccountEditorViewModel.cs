using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Core.Accounts;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class AccountEditorViewModel:ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly Account _account;

        private readonly Account _oldAccount;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly AccountDependencyCleanupService _dependencyCleanupService;

        private readonly AccountPushService _accountPushService;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private TypeAccount _type;

        [ObservableProperty]
        private string _currentBalance;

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

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnNameChanged(string value)
        {
            ValidateName();
        }

        partial void OnTypeChanged(TypeAccount value)
        {
            ValidateType();
        }

        partial void OnCurrentBalanceChanged(string value)
        {
            ValidateCurrentBalance();
        }

        partial void OnIsActiveChanged(bool value)
        {
            _account.IsActive = value;
        }

        public ObservableCollection<TypeAccount> TypeAccounts { get; } = new();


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

        public AccountEditorViewModel(Account? account)
        {
            _context = new FinTrackContext();
            _dependencyCleanupService = new AccountDependencyCleanupService(_context);
            _accountPushService = new AccountPushService(_context);
            _account = new Account
            {
                FamilyMemberId = Session.CurrentFamilyMemberId,
                ServerFamilyMemberId = Session.CurrentServerFamilyMemberId
            };
            if (account == null)
            {
                SetAccessControl(true);
                NameWork = "Добавление нового счета";
                CurrentBalance = "0,00";
                _account.SyncState = SyncState.Created;
            }
            else
            {
                _oldAccount = _context.Accounts.First(c => c.Id == account.Id 
                    && c.FamilyMemberId == Session.CurrentFamilyMemberId);
                _account.CopyAccount(_oldAccount);
                if (_account.SyncState != SyncState.Created)
                {
                    _account.SyncState = SyncState.Updated;
                }
                Name = _account.Name;
                Type = _account.Type;
                CurrentBalance = _account.CurrentBalance.ToString("F2", CultureInfo.CurrentCulture);
                IsActive= _account.IsActive;
                SetAccessControl(false);
                NameWork = "Редактирование счета";
            }
            LoadTypeAccounts();
        }

        [RelayCommand]
        private void Edit()
        {
            _isEditMode = true;
            SetAccessControl(true);
        }

        [RelayCommand]
        private async Task Delete()
        {
            var operation = _context.Operations.AnyAsync(c => (c.AccountFromId == _oldAccount.Id || c.AccountToId == _oldAccount.Id)
            && c.FamilyMemberId == Session.CurrentFamilyMemberId && c.SyncState != SyncState.Deleted);
            if (!await operation)
            {
                var budget = _context.Budgets.AnyAsync(c => c.AccountId == _oldAccount.Id
                    && c.FamilyMemberId == Session.CurrentFamilyMemberId && c.SyncState != SyncState.Deleted);

                var reminder = _context.Reminders.AnyAsync(c => c.AccountId == _oldAccount.Id
                    && c.FamilyMemberId == Session.CurrentFamilyMemberId && c.SyncState != SyncState.Deleted);

                var finanicalGoal = _context.FinancialGoals.AnyAsync(c => c.AccountId == _oldAccount.Id
                    && c.FamilyMemberId == Session.CurrentFamilyMemberId && c.SyncState != SyncState.Deleted);

                var related = new List<string>();

                if (await budget)
                    related.Add("бюджеты");

                if (await reminder)
                    related.Add("напоминания");

                if (await finanicalGoal)
                    related.Add("финансовая цель");

                var relatedText = related.Count > 0
                    ? $" Также будут удалены связанные {string.Join(" и ", related)}."
                    : "";

                string messageBoxText = $"Счет будет безвозвратно удален.{relatedText} Продолжить?";
                string caption = "Word Processor";
                MessageBoxButton button = MessageBoxButton.YesNo;
                MessageBoxImage icon = MessageBoxImage.Warning;
                MessageBoxResult result;

                result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

                if (result == MessageBoxResult.Yes)
                {
                    if (_account != null)
                    {
                        if (_oldAccount.SyncState == SyncState.Created)
                        {
                            _context.Accounts.Remove(_oldAccount);
                        }
                        else
                        {
                            _oldAccount.SyncState = SyncState.Deleted;
                            _oldAccount.UpdatedAt = DateTime.UtcNow;
                            _context.Accounts.Update(_oldAccount);
                        }
                        
                        _context.SaveChanges();
                        _dependencyCleanupService.CleanupAccountDependencies(_oldAccount);                       
                        await _accountPushService.PushDeletedAccountsAsync();
                        RequestClose?.Invoke(true);
                        _context.Dispose();
                    }
                }
            }
            else
            {
                string messageBoxText = "Невозможно удалить счет, по которому есть операции. Счет будет архивирован. Продолжить?";
                string caption = "Word Processor";
                MessageBoxButton button = MessageBoxButton.YesNo;
                MessageBoxImage icon = MessageBoxImage.Warning;
                MessageBoxResult result;

                result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

                if (result == MessageBoxResult.Yes)
                {
                    if (_account != null)
                    {
                        _oldAccount.SyncState = SyncState.Updated;
                        _oldAccount.IsActive = false;
                        _oldAccount.UpdatedAt = DateTime.UtcNow;
                        _context.Accounts.Update(_oldAccount);
                        _context.SaveChanges();
                        await _accountPushService.PushCreatedAccountsAsync();
                        RequestClose?.Invoke(true);
                        _context.Dispose();
                    }
                }

            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ValidateName();
            ValidateType();
            ValidateCurrentBalance();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (_isEditMode)
            {
                _oldAccount.CopyAccount(_account);
                _oldAccount.UpdatedAt = DateTime.UtcNow;
                _context.Accounts.Update(_oldAccount);
            }
            else
            {
                var account = _context.Accounts
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Name == Name && u.Type == Type 
                    && u.FamilyMemberId == Session.CurrentFamilyMemberId);

                if (account != null)
                {
                    MessageBox.Show("Такой счет уже существует.");
                    return;
                }
                _account.IsActive = true;
                _account.UpdatedAt = DateTime.UtcNow;
                _context.Accounts.Add(_account);
            }
            _context.SaveChanges();
            await _accountPushService.PushCreatedAccountsAsync();
            RequestClose?.Invoke(true);
            _context.Dispose();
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
                _context.Dispose();
            }
        }

        private void SetAccessControl(bool isEdit)
        {
            IsReadOnlyTextBox = !isEdit;
            IsEnabledType = isEdit;
            IsEnabledActivityAccount = isEdit;
            IsVisibleSaveButtons = isEdit;
            IsVisibleEditButtons = !isEdit;

            if (_oldAccount != null)
            {
                IsVisibleActivityAccount = true;
                IsReadOnlyBalanceTextBox = true;
                if(_oldAccount.Type==TypeAccount.Финансовая_цель)
                {
                    IsEnabledType = false;
                }
            }
        }

        private void LoadTypeAccounts()
        {
            TypeAccounts.Clear();
            bool includeFinancialGoal = true;
            if (_oldAccount != null && _oldAccount.Type!= TypeAccount.Финансовая_цель) 
            {
                includeFinancialGoal = false;
            }

            foreach (var type in Enum.GetValues(typeof(TypeAccount)).Cast<TypeAccount>())
            {
                if (!includeFinancialGoal && type == TypeAccount.Финансовая_цель)
                    continue;
                TypeAccounts.Add(type);
            }
        }


        private void ValidateName()
        {
            ClearErrors(nameof(Name));
            if (string.IsNullOrWhiteSpace(Name))
            {
                AddError(nameof(Name), "Название счета не должно быть пустым.");
                return;
            }
            if (!ValueValidator.CheckStringInRange(Name, 1, 50))
            {
                AddError(nameof(Name), "Длина названия должна быть от 1 до 50 символов.");
                return;
            }
            _account.Name = Name;
        }

        private void ValidateType()
        {
            ClearErrors(nameof(Type));
            if (!Enum.IsDefined(typeof(TypeAccount), Type))
            {
                AddError(nameof(Type), "Выберите корректный тип категории.");
                return;
            }
            _account.Type = Type;
        }

        private void ValidateCurrentBalance()
        {
            ClearErrors(nameof(CurrentBalance));
            if (string.IsNullOrWhiteSpace(CurrentBalance))
            {
                AddError(nameof(CurrentBalance), "Текущий баланс не должен быть пустым.");
                return;
            }

            if (!decimal.TryParse(CurrentBalance, out decimal amount))
            {
                AddError(nameof(CurrentBalance), "Введите корректное число.");
                return;
            }

            if(!ValueValidator.CheckNumberInRange(amount, -1, decimal.MaxValue))
            {
                AddError(nameof(CurrentBalance), "Баланс не может быть отрицательным.");
                return;
            }
            _account.CurrentBalance = amount;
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
