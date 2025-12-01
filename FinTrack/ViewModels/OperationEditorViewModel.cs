using Azure;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using FinTrack.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Operation = FinTrack.Models.Operation;

namespace FinTrack.ViewModels
{
    public partial class OperationEditorViewModel:ObservableObject
    {
        private readonly FinTrackContext _context;

        private readonly OperationService _operationService;

        private readonly Operation _operation;

        private readonly Operation _oldOperation;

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
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButtons;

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

        partial void OnDateChanged(DateTime value)
        {
            _operation.Date = value;
        }
        partial void OnTypeChanged(TypeOperation value)
        {
            _operation.Type = value;
            SetAccountsVisibilityByType();
        }

        partial void OnCategoryChanged(Category? value)
        {
            _operation.CategoryId = value?.Id;
            _operation.Category = value;
        }

        partial void OnAccountFromChanged(Account? value)
        {
            _operation.AccountFromId = value?.Id;
            _operation.AccountFrom = value;
            UpdateAccountToList();
        }

        partial void OnAccountToChanged(Account? value)
        {
            _operation.AccountToId = value?.Id;
            _operation.AccountTo = value;
        }

        partial void OnSumChanged(string value)
        {

            if(decimal.TryParse(value, out decimal d))
            {
                _operation.Sum = d;
            }         
        }

        partial void OnDescriptionChanged(string? value)
        {
            _operation.Description = value;
        }

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> AccountsFrom { get; } = new ObservableCollection<Account>();

        public ObservableCollection<Account> AccountsTo { get; } = new ObservableCollection<Account>();    

        public Array TypeOperations => Enum.GetValues(typeof(TypeOperation));

        public event Action<bool>? RequestClose;

        public OperationEditorViewModel(Operation? operation)
        {
            _context = new FinTrackContext();
            _operationService = new OperationService(_context);
            _operation = new Operation();
            _operation.UserId=Session.CurrentUser.Id;
            if (operation == null)
            { 
                Date= DateTime.Now;
                Type = TypeOperation.Расход;
                SetAccessControl(true);
                NameWork = "Добавление новой операции";
            }
            else
            {
                _oldOperation = _context.Operations.AsNoTracking().First(o => o.Id == operation.Id);
                _operation.CopyOperation(operation);
                SetAccessControl(false);
                Date = _operation.Date;
                Type= _operation.Type;
                Category= _context.Categories.FirstOrDefault(c => c.Id == operation.CategoryId);
                AccountFrom = _context.Accounts.FirstOrDefault(c => c.Id == operation.AccountFromId);
                AccountTo = _context.Accounts.FirstOrDefault(c => c.Id == operation.AccountToId);
                Sum = _operation.Sum.ToString("F2", CultureInfo.CurrentCulture);
                Description = _operation.Description;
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
        private void Delete()
        {
            string messageBoxText = "Операция будет безвозвратно удалена. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                    _operationService.DeleteOperation(_oldOperation);
                    RequestClose?.Invoke(true);         
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (Sum == null)
            {
                MessageBox.Show("Заполните поле суммы!");
                return;
            }

            if(Date > DateTime.Now)
            {
                MessageBox.Show("Дата операции не может быть в будущем");
                return;
            }
            bool success;
            if (_isEditMode)
            {
                success=_operationService.UpdateOperation(_oldOperation, _operation);
            }
            else
            {
                if(Type==TypeOperation.Доход && AccountTo==null && Category == null
                    || Type == TypeOperation.Расход && AccountFrom == null && Category == null
                    || Type == TypeOperation.Перевод && AccountFrom == null && AccountTo == null)
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }
                success = _operationService.AddOperation(_operation);
            }
            if(!success)
            {
                MessageBox.Show("Недостаточно денег на счету.");
                return;
            }
            RequestClose?.Invoke(true);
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

        private void SetAccessControl(bool isEdit)
        {
            IsReadOnlyTextBox = !isEdit;
            IsEnabledComboBox = isEdit;
            IsVisibleEditButtons = !isEdit;
            IsVisibleSaveButtons = isEdit;
        }

        private void SetAccountsVisibilityByType()
        {
            var query = _context.Categories.AsQueryable();
            switch (Type)
            {
                case (TypeOperation.Доход):
                    IsVisibleAccountFrom = false;
                    IsVisibleAccountTo = true;
                    IsVisibleCategory = true;
                    query = query.Where(c => c.Type == TypeCategory.Доход);
                    break;

                case (TypeOperation.Расход):
                    IsVisibleAccountFrom = true;
                    IsVisibleAccountTo = false;
                    IsVisibleCategory = true;
                    query = query.Where(c => c.Type == TypeCategory.Расход);
                    break;
                case (TypeOperation.Перевод):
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
            var accounts = _context.Accounts.Where(c => c.IsActive == true).ToList();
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
    }
}
