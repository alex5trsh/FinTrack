using Azure;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class BudgetEditorViewModel: ObservableObject
    {
        private readonly FinTrackContext _context;

        private readonly Budget _budget;

        private readonly Budget _oldBudget;

        [ObservableProperty]
        private Category _category;

        [ObservableProperty]
        private Account _account;

        [ObservableProperty]
        private DateTime _StartOfPeriod;

        [ObservableProperty]
        private DateTime _EndOfPeriod;

        [ObservableProperty]
        private string _limitAmount;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButton;

        [ObservableProperty]
        private bool _isVisibleDeleteButton;

        [ObservableProperty]
        private bool _isVisibleProgressBar;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _isEnabledComboBox;

        [ObservableProperty]
        private bool _isEnabledStartOfPeriod;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        partial void OnCategoryChanged(Category? value)
        {
            _budget.CategoryId = value?.Id;
            _budget.Category = value;
        }

        partial void OnAccountChanged(Account? value)
        {
            _budget.AccountId = value?.Id;
            _budget.Account = value;
        }


        partial void OnStartOfPeriodChanged(DateTime value)
        {
            _budget.StartOfPeriod = value;
        }

        partial void OnEndOfPeriodChanged(DateTime value)
        {
            _budget.EndOfPeriod = value;
        }

        partial void OnLimitAmountChanged(string value)
        {

            if (decimal.TryParse(value, out decimal d))
            {
                _budget.LimitAmount = d;
            }
        }

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public event Action<bool>? RequestClose;

        public BudgetEditorViewModel(Budget? budget)
        {
            _context = new FinTrackContext();
            _budget = new Budget();
            _budget.UserId = Session.CurrentUser.Id;
            if (budget == null)
            {
                StartOfPeriod = DateTime.Today;
                EndOfPeriod = DateTime.Today.AddDays(1);
                SetAccessControl(true);
                NameWork = "Добавление новой финансовой цели";
            }
            else
            {
                _oldBudget = _context.Budgets.AsNoTracking().First(o => o.Id == budget.Id);
                _budget.CopyBudget(budget);
                Category = _context.Categories.FirstOrDefault(c => c.Id == budget.CategoryId);
                Account = _context.Accounts.FirstOrDefault(c => c.Id == budget.AccountId);
                StartOfPeriod = _budget.StartOfPeriod;
                EndOfPeriod = _budget.EndOfPeriod;
                LimitAmount = _budget.LimitAmount.ToString("F2", CultureInfo.CurrentCulture);
                NameWork = "Редактирование финансовой цели";
                //CheckFinancialGoalAchieved();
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
                _context.Budgets.Remove(_oldBudget);
                _context.SaveChanges();
                RequestClose?.Invoke(true);
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (LimitAmount == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (StartOfPeriod.Date >= EndOfPeriod.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!");
                return;
            }

            if(Category==null && Account == null)
            {
                MessageBox.Show("Должно быть заполнено одно из полей: категория или счет.");
                return;
            }

            var query = _context.Budgets.AsQueryable();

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
                _context.Budgets.Update(_oldBudget);
            }
            else
            {
                _context.Budgets.Add(_budget);
            }
            _context.SaveChanges();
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
            IsVisibleSaveButtons = isEdit;
            SetVisibilityByDate(isEdit);
            if (_oldBudget != null)
            {
                IsVisibleProgressBar = true;
                IsEnabledStartOfPeriod = false;
            }
            else
            {
                IsVisibleProgressBar = false;
                IsEnabledStartOfPeriod = true;
            }
        }

        private void LoadCollections()
        {
            Categories.Clear();
            var noCategory = new Category(Session.CurrentUser.Id, null, "Без категории", TypeCategory.Доход);
            noCategory.Id = -1;
            Categories.Add(noCategory);
            var categories = _context.Categories.Where(c => c.ParentCategoryId == null && c.Type==TypeCategory.Расход).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            Accounts.Clear();
            var noAccount = new Account(Session.CurrentUser.Id, "Без счета", TypeAccount.Наличные, 0);
            noAccount.Id = -1;
            Accounts.Add(noAccount);
            var accounts = _context.Accounts.Where(c => c.IsActive == true && c.Type!=TypeAccount.Финансовая_цель).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }
        }

        private void SetVisibilityByDate(bool isEdit)
        {
            if (!isEdit)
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

        //private void CheckFinancialGoalAchieved()
        //{

        //    if (_oldFinancialGoal.Sum == Account.CurrentBalance)
        //    {
        //        string messageBoxText = "Ваша цель достигнута, подтвердите достижение цели.";
        //        string caption = "Word Processor";
        //        MessageBoxButton button = MessageBoxButton.OKCancel;
        //        MessageBoxImage icon = MessageBoxImage.Question;
        //        MessageBoxResult result;

        //        result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

        //        if (result == MessageBoxResult.OK)
        //        {
        //            _oldFinancialGoal.Status = Status.Достигнуто;
        //            _context.FinancialGoals.Update(_oldFinancialGoal);
        //        }
        //    }
        //}
    }
}
