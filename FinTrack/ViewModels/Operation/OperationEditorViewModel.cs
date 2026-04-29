using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Core.Accounts;
using FinTrack.Services.Core.Operations;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using Operation = FinTrack.Models.Operation;

namespace FinTrack.ViewModels
{
    public partial class OperationEditorViewModel:ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly TransactionService _transactionService;

        private readonly OperationCheckService _operationCheckService;

        private readonly Operation _operation;

        private readonly Operation _oldOperation;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly OperationPushService _operationPushService;

        [ObservableProperty]
        private DateTime _date;

        [ObservableProperty]
        private TypeOperation _type;

        [ObservableProperty]
        private Category? _category;

        [ObservableProperty]
        private Account? _accountFrom;

        [ObservableProperty]
        private Account? _accountTo;

        [ObservableProperty]
        private string _sum;

        [ObservableProperty]
        private string? _description;

        [ObservableProperty]
        private string _familyMemberName;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButtons;

        [ObservableProperty]
        private bool _isOwnerVisible;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _isEnabledComboBox;

        [ObservableProperty]
        private bool _isVisibleAccountFrom;

        [ObservableProperty]
        private bool _isVisibleAccountTo;

        [ObservableProperty]
        private bool _isVisibleCategory;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnDateChanged(DateTime value)
        {
            ValidateDate();
        }
        partial void OnTypeChanged(TypeOperation value)
        {
            ValidateType();
            SetAccountsVisibilityByType();
        }

        partial void OnCategoryChanged(Category? value)
        {
            ValidateCategory();
        }

        partial void OnAccountFromChanged(Account? value)
        {
            ValidateAccountFrom();
            UpdateAccountToList();
        }

        partial void OnAccountToChanged(Account? value)
        {
            ValidateAccountTo();
        }

        partial void OnSumChanged(string value)
        {
            ValidateSum();                  
        }

        partial void OnDescriptionChanged(string? value)
        {
            ValidateDescription();
        }

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> AccountsFrom { get; } = new ObservableCollection<Account>();

        public ObservableCollection<Account> AccountsTo { get; } = new ObservableCollection<Account>();    

        public List<TypeOperation> TypeOperations { get; } = Enum.GetValues(typeof(TypeOperation)).Cast<TypeOperation>().ToList();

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

        public OperationEditorViewModel(Operation? operation)
        {
            _context = new FinTrackContext();
            _transactionService = new TransactionService(_context);
            _operationCheckService = new OperationCheckService(_context);
            _operationPushService = new OperationPushService(_context);
            _operation = new Operation
            {
                FamilyMemberId = Session.CurrentFamilyMemberId,
                ServerFamilyMemberId = Session.CurrentServerFamilyMemberId
            };
            if (operation == null)
            { 
                Date= DateTime.Now;
                Type = TypeOperation.Expense;
                SetAccessControl(true);
                NameWork = "Добавление новой операции";
                _operation.SyncState = SyncState.Created;
            }
            else
            {
                _oldOperation = _context.Operations.Include(a => a.FamilyMember)
                    .ThenInclude(fm => fm.User)
                    .First(o => o.FamilyMember.FamilyId == Session.CurrentFamilyId
                    && o.Id == operation.Id);
                _operation.CopyOperation(operation);
                SetAccessControl(false);
                if (_operation.SyncState != SyncState.Created)
                {
                    _operation.SyncState = SyncState.Updated;
                }
                Date = _operation.Date;
                Type= _operation.Type;
                Category= _context.Categories.FirstOrDefault(c => c.FamilyId == Session.CurrentFamilyId 
                    && c.Id == operation.CategoryId);
                AccountFrom = _context.Accounts.FirstOrDefault(c => c.FamilyMemberId == Session.CurrentFamilyMemberId 
                    && c.Id == operation.AccountFromId);
                AccountTo = _context.Accounts.FirstOrDefault(c => c.FamilyMemberId == Session.CurrentFamilyMemberId 
                    && c.Id == operation.AccountToId);
                Sum = _operation.Sum.ToString("F2", CultureInfo.CurrentCulture);
                Description = _operation.Description;
                FamilyMemberName = _oldOperation.FamilyMember.User.Name;
                NameWork = "Редактирование операции";
            }
            LoadAccounts();
            SetAccountsVisibilityByType();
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
            string messageBoxText = "Операция будет безвозвратно удалена. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                _transactionService.DeleteOperation(_oldOperation);
                await _operationPushService.PushDeletedOperationsAsync();
                RequestClose?.Invoke(true);
                _context.Dispose();
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ValidateDate();
            ValidateType();
            ValidateCategory();
            ValidateAccountFrom();
            ValidateAccountTo();
            ValidateSum();
            ValidateDescription();


            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            bool success;
            if (_isEditMode)
            {
                success=_transactionService.UpdateOperation(_oldOperation, _operation);
            }
            else
            {
                success = _transactionService.AddOperation(_operation);
            }
            if(!success)
            {
                MessageBox.Show("Недостаточно денег на счету.");
                return;
            }
            await _operationPushService.PushCreatedOperationsAsync();
            _operationCheckService.ApplyRules(_operation);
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
            if (_operation.FamilyMemberId != Session.CurrentFamilyMemberId)
            {
                IsReadOnlyTextBox = true;
                IsEnabledComboBox = false;
                IsVisibleSaveButtons = false;
                IsVisibleEditButtons = false;
            }
            else
            {
                IsReadOnlyTextBox = !isEdit;
                IsEnabledComboBox = isEdit;
                IsVisibleSaveButtons = isEdit;
                IsVisibleEditButtons = !isEdit;
            }
            if (_oldOperation != null)
                IsOwnerVisible = true;
        }

        private void SetAccountsVisibilityByType()
        {
            var query = _context.Categories.AsQueryable();
            switch (Type)
            {
                case (TypeOperation.Income):
                    IsVisibleAccountFrom = false;
                    IsVisibleAccountTo = true;
                    IsVisibleCategory = true;
                    query = query.Where(c => c.Type == TypeCategory.Income);
                    break;

                case (TypeOperation.Expense):
                    IsVisibleAccountFrom = true;
                    IsVisibleAccountTo = false;
                    IsVisibleCategory = true;
                    query = query.Where(c => c.Type == TypeCategory.Expense);
                    break;
                case (TypeOperation.Transfer):
                    IsVisibleAccountFrom = true;
                    IsVisibleAccountTo = true;
                    IsVisibleCategory = false;
                    break;
            }

            var categories = query
                .Include(c =>c.ParentCategory)
                .OrderBy(c => c.ParentCategoryId)
                .ThenBy(c => c.Name)
                .ToList();

            LoadCategories(categories);          
        }

        private void LoadCategories(List<Category> categories)
        {
            Categories.Clear();
            var parents = categories.Where(c => c.ParentCategoryId == null).OrderBy(c => c.Name).ToList();
            var children = categories.Where(c => c.ParentCategoryId != null).OrderBy(c => c.Name).ToList();
            foreach (var parent in parents)
            {
                Categories.Add(parent);
                var sub = children.Where(c => c.ParentCategoryId == parent.Id).ToList();
                foreach (var child in sub)
                {
                    Categories.Add(child);
                }
            }
        }

        private void LoadAccounts()
        {
            var accounts = _context.Accounts.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
            && c.IsActive == true 
            && c.SyncState != SyncState.Deleted).ToList();
            foreach (var account in accounts)
            {
                AccountsFrom.Add(account);
                AccountsTo.Add(account);
            }
        }

        private void UpdateAccountToList()
        {
            if (AccountFrom != null)
            {
                var query = _context.Accounts.AsQueryable();
                query = query.Where(c => c.Id != AccountFrom.Id);
                var filteredAccounts = query.ToList();

                AccountsTo.Clear();
                foreach (var account in filteredAccounts)
                {
                    AccountsTo.Add(account);
                }
            }
        }

        private void ValidateDate()
        {
            ClearErrors(nameof(Date));
            if (Date.Date > DateTime.Today.Date)
            {
                AddError(nameof(Date), "Дата операции не должна быть больше сегодняшей даты.");
            }
            _operation.Date = Date;
        }

        private void ValidateType()
        {
            ClearErrors(nameof(Type));
            if (!Enum.IsDefined(typeof(TypeOperation), Type))
            {
                AddError(nameof(Type), "Выберите корректный тип операции.");
                return;
            }
            _operation.Type = Type;
        }

        private void ValidateCategory()
        {
            ClearErrors(nameof(Category));
            if (Type == TypeOperation.Income && Category == null)
            {
                AddError(nameof(Category), "У операции с типом Доход должна быть указана категория.");
            }
            if (Type == TypeOperation.Expense && Category == null)
            {
                AddError(nameof(Category), "У операции с типом Расход должна быть указана категория.");
            }
            if (Type == TypeOperation.Transfer && Category != null)
            {
                AddError(nameof(Category), "У операции с типом Перевод не должна быть указана категория.");
            }

            _operation.CategoryId = Category?.Id;
            _operation.Category = Category;
            _operation.ServerCategoryId = Category?.ServerId;
        }

        private void ValidateAccountFrom()
        {
            ClearErrors(nameof(AccountFrom));
            if(Type == TypeOperation.Income && AccountFrom!=null)
            {
                AddError(nameof(AccountFrom), "У операции с типом Доход не должно быть счета откуда.");
            }
            if (Type == TypeOperation.Expense && AccountFrom == null)
            {
                AddError(nameof(AccountFrom), "У операции с типом Расход должен быть счет откуда.");
            }
            if (Type == TypeOperation.Transfer && AccountFrom == null)
            {
                AddError(nameof(AccountFrom), "У операции с типом Перевод должен быть счет откуда.");
            }

            _operation.AccountFromId = AccountFrom?.Id;
            _operation.AccountFrom = AccountFrom;
            _operation.ServerAccountFromId = AccountFrom?.ServerId;
        }

        private void ValidateAccountTo()
        {
            ClearErrors(nameof(AccountTo));
            if (Type == TypeOperation.Income && AccountTo == null)
            {
                AddError(nameof(AccountTo), "У операции с типом Доход должен быть счет куда.");
            }
            if (Type == TypeOperation.Expense && AccountTo != null)
            {
                AddError(nameof(AccountTo), "У операции с типом Расход не должно быть счета куда.");
            }
            if (Type == TypeOperation.Transfer && AccountTo == null)
            {
                AddError(nameof(AccountTo), "У операции с типом Перевод должен быть счет куда.");
            }

            _operation.AccountToId = AccountTo?.Id;
            _operation.AccountTo = AccountTo;
            _operation.ServerAccountToId = AccountTo?.ServerId;
        }

        private void ValidateSum()
        {
            ClearErrors(nameof(Sum));
            if (string.IsNullOrWhiteSpace(Sum))
            {
                AddError(nameof(Sum), "Сумма не должна быть пустой.");
                return;
            }

            if (!decimal.TryParse(Sum, out decimal sum))
            {
                AddError(nameof(Sum), "Введите корректное число.");
                return;
            }

            if (!ValueValidator.CheckNumberInRange(sum, 0, decimal.MaxValue))
            {
                AddError(nameof(Sum), "Сумма не может быть отрицательной.");
                return;
            }

            _operation.Sum = sum;
        }

        private void ValidateDescription()
        {
            ClearErrors(nameof(Description));
            if (Description != null && !ValueValidator.CheckStringToMaxLength(Description, 500))
            {
                AddError(nameof(Description), "Описание не может быть более 500 символов.");
                return;
            }
            _operation.Description = Description;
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
