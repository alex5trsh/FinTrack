using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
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
    public partial class BudgetEditorViewModel: ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly Budget _budget;

        private readonly Budget _oldBudget;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly BudgetPushService _budgetPushService;

        [ObservableProperty]
        private Category _category;

        [ObservableProperty]
        private Account _account;

        [ObservableProperty]
        private DateTime _startOfPeriod;

        [ObservableProperty]
        private DateTime _endOfPeriod;

        [ObservableProperty]
        private string _limitAmount;

        [ObservableProperty]
        private string _familyMemberName;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButton;

        [ObservableProperty]
        private bool _isVisibleDeleteButton;

        [ObservableProperty]
        private bool _isOwnerVisible;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _isEnabledComboBox;

        [ObservableProperty]
        private bool _isEnabledStartOfPeriod;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnCategoryChanged(Category? value)
        {
            ValidateCategoryAndAccount();
        }

        partial void OnAccountChanged(Account? value)
        {
            ValidateCategoryAndAccount();
        }

        partial void OnStartOfPeriodChanged(DateTime value)
        {
            ValidateStartOfPeriod();
        }

        partial void OnEndOfPeriodChanged(DateTime value)
        {
            ValidateEndOfPeriod();
        }

        partial void OnLimitAmountChanged(string value)
        {
            ValidateLimitAmount();
        }

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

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

        public BudgetEditorViewModel(Budget? budget)
        {
            _context = new FinTrackContext();
            _budgetPushService = new BudgetPushService(_context);
            _budget = new Budget
            {
                FamilyMemberId = Session.CurrentFamilyMemberId,
                ServerFamilyMemberId = Session.CurrentServerFamilyMemberId
            };
            if (budget == null)
            {
                StartOfPeriod = DateTime.Today;
                EndOfPeriod = DateTime.Today.AddDays(1);
                SetAccessControl(true);
                NameWork = "Добавление нового бюджета";
                _budget.SyncState = SyncState.Created;
            }
            else
            {
                _oldBudget = _context.Budgets.Include(a => a.FamilyMember)
                    .ThenInclude(fm => fm.User)
                    .First(o => o.Id == budget.Id 
                    && o.FamilyMember.FamilyId == Session.CurrentFamilyId);
                _budget.CopyBudget(budget);
                if (_budget.SyncState != SyncState.Created)
                {
                    _budget.SyncState = SyncState.Updated;
                }
                Category = _context.Categories.FirstOrDefault(c => c.Id == budget.CategoryId 
                && c.FamilyId == Session.CurrentFamilyId);
                Account = _context.Accounts.FirstOrDefault(c => c.Id == budget.AccountId 
                && c.FamilyMemberId == Session.CurrentFamilyMemberId);
                StartOfPeriod = _budget.StartOfPeriod;
                EndOfPeriod = _budget.EndOfPeriod;
                LimitAmount = _budget.LimitAmount.ToString("F2", CultureInfo.CurrentCulture);
                FamilyMemberName = _oldBudget.FamilyMember.User.Name;
                NameWork = "Редактирование бюджета";
                SetAccessControl(false);
            }
            LoadCollections();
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
            string messageBoxText = "Бюджет будет безвозвратно удален. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if(_oldBudget.SyncState == SyncState.Created)
                {
                    _context.Budgets.Remove(_oldBudget);
                }
                else
                {
                    _oldBudget.SyncState = SyncState.Deleted;
                    _oldBudget.UpdatedAt = DateTime.UtcNow;
                    _context.Budgets.Update(_oldBudget);
                }
                
                _context.SaveChanges();                       
                await _budgetPushService.PushDeletedBudgetsAsync();
                RequestClose?.Invoke(true);
                _context.Dispose();
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ValidateCategoryAndAccount();
            ValidateStartOfPeriod();
            ValidateEndOfPeriod();
            ValidateLimitAmount();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            var query = _context.Budgets.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId).AsQueryable();

            if (Category != null)
            {
                query = query.Where(b => b.CategoryId == Category.Id);
            }
            else
            {
                query = query.Where(b => b.CategoryId == null);
            }

            if (Account != null)
            {
                query = query.Where(b => b.AccountId == Account.Id);
            }
            else
            {
                query = query.Where(b => b.AccountId == null);
            }
            if (_oldBudget != null)
            {
                query = query.Where(b => b.Id != _oldBudget.Id);
            }

            query = query.Where(b =>
                StartOfPeriod.Date <= b.EndOfPeriod.Date &&
                EndOfPeriod.Date >= b.StartOfPeriod.Date);

            var budget = query.FirstOrDefault();

            if (budget != null)
            {
                MessageBox.Show("Бюджет пересекается с существующим бюджетом по этой категории и счету.");
                return;
            }

            if (_isEditMode)
            {
                _oldBudget.CopyBudget(_budget);
                _oldBudget.UpdatedAt = DateTime.UtcNow;
                _context.Budgets.Update(_oldBudget);
            }
            else
            {
                _budget.UpdatedAt = DateTime.UtcNow;
                _context.Budgets.Add(_budget);
            }
            _context.SaveChanges();
            await _budgetPushService.PushCreatedBudgetsAsync();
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
            if (_budget.FamilyMemberId != Session.CurrentFamilyMemberId)
            {
                IsReadOnlyTextBox = true;
                IsEnabledComboBox = false;
                IsVisibleSaveButtons = false;
            }
            else
            {
                IsReadOnlyTextBox = !isEdit;
                IsEnabledComboBox = isEdit;
                IsVisibleSaveButtons = isEdit;
            }

            if(_oldBudget != null) 
                IsOwnerVisible = true;

            SetVisibilityByDate(isEdit);
            if (_budget.FamilyMemberId != Session.CurrentFamilyMemberId && _oldBudget != null)
            {
                IsEnabledStartOfPeriod = false;
            }
            else
            {
                IsEnabledStartOfPeriod = true;
            }
        }

        private void LoadCollections()
        {
            Categories.Clear();
            var noCategory = new Category {Name= "Без категории" };
            Categories.Add(noCategory);
            var categories = _context.Categories.Where(c => c.FamilyId == Session.CurrentFamilyId 
            && c.ParentCategoryId == null 
            && c.Type==TypeCategory.Expense
            && c.SyncState != SyncState.Deleted).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            Accounts.Clear();
            var noAccount = new Account { Name = "Без счета" };
            Accounts.Add(noAccount);
            var accounts = _context.Accounts.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
            && c.IsActive == true 
            && c.Type!=TypeAccount.FinancialGoal
            && c.SyncState != SyncState.Deleted).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }
        }

        private void SetVisibilityByDate(bool isEdit)
        {
            if (_budget.FamilyMemberId == Session.CurrentFamilyMemberId && !isEdit)
            {
                if(EndOfPeriod.Date>=DateTime.Today)
                {
                    IsVisibleEditButton = true;
                }
                IsVisibleDeleteButton = true;
            }
            else
            {
                IsVisibleDeleteButton = false;
                IsVisibleEditButton = false;
            }
        }

        private void ValidateCategoryAndAccount()
        {
            ClearErrors(nameof(Category));
            ClearErrors(nameof(Account));
            if ((Category == null || Category.Id == 0) && (Account == null || Account.Id == 0))
            {
                AddError(nameof(Category), "Укажите категорию или счет.");
                AddError(nameof(Account), "Укажите категорию или счет.");
                return;
            }
            _budget.CategoryId = Category?.Id;
            _budget.Category = Category;
            _budget.ServerCategoryId = Category?.ServerId;
            _budget.AccountId = Account?.Id;
            _budget.Account = Account;
            _budget.ServerAccountId = Account?.ServerId;
        }

        private void ValidateStartOfPeriod()
        {
            ClearErrors(nameof(StartOfPeriod));
            if(StartOfPeriod == default)
            {
                AddError(nameof(StartOfPeriod), "Введите дату начала.");
                return;
            }
            if (EndOfPeriod != default && !ValueValidator.CheckStartAndEndDates(StartOfPeriod, EndOfPeriod))
            {
                AddError(nameof(StartOfPeriod), "Начало периода не может быть больше конца периода.");
                return;
            }
            _budget.StartOfPeriod = StartOfPeriod;
        }

        private void ValidateEndOfPeriod()
        {
            ClearErrors(nameof(EndOfPeriod));
            if (EndOfPeriod == default)
            {
                AddError(nameof(EndOfPeriod), "Введите дату окончания.");
                return;
            }
            if (StartOfPeriod != default && !ValueValidator.CheckStartAndEndDates(StartOfPeriod, EndOfPeriod))
            {
                AddError(nameof(EndOfPeriod), "Конец периода не может быть меньше начала периода.");
                return;
            }
            _budget.EndOfPeriod = EndOfPeriod;
        }

        private void ValidateLimitAmount()
        {
            ClearErrors(nameof(LimitAmount));
            if (string.IsNullOrWhiteSpace(LimitAmount))
            {
                AddError(nameof(LimitAmount), "Лимит не должен быть пустым.");
                return;
            }

            if (!decimal.TryParse(LimitAmount, out decimal limit))
            {
                AddError(nameof(LimitAmount), "Введите корректное число.");
                return;
            }

            if (!ValueValidator.CheckNumberInRange(limit, 0, decimal.MaxValue))
            {
                AddError(nameof(LimitAmount), "Лимит не может быть отрицательным.");
                return;
            }
            _budget.LimitAmount = limit;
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
