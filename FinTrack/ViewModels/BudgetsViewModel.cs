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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.ViewModels
{
    public partial class BudgetsViewModel: ObservableObject
    {
        

        [ObservableProperty]
        private Budget _selectedBudget;

        [ObservableProperty]
        private Category _category;

        [ObservableProperty]
        private Account _account;

        [ObservableProperty]
        private DateTime _StartOfPeriod;

        [ObservableProperty]
        private DateTime _EndOfPeriod;

        [ObservableProperty]
        private decimal _limitAmount;

        [ObservableProperty]
        private decimal _spent;

        [ObservableProperty]
        private DateTime _startOfPeriodFilter = Session.CurrentUser.DateOfRegistration;

        [ObservableProperty]
        private DateTime _endOfPeriodFilter=DateTime.Today.AddYears(1);

        [ObservableProperty]
        private string _minSumFilter;

        [ObservableProperty]
        private string _maxSumFilter;

        [ObservableProperty]
        private Category _selectedCategoryFilter;

        [ObservableProperty]
        private Account _selectedAccountFilter;

        private FinTrackContext _context;

        private BudgetService _budgetService;

        partial void OnStartOfPeriodFilterChanged(DateTime value) => ApplyFilter();

        partial void OnEndOfPeriodFilterChanged(DateTime value) => ApplyFilter();

        partial void OnMinSumFilterChanged(string value) => ApplyFilter();

        partial void OnMaxSumFilterChanged(string value) => ApplyFilter();

        partial void OnSelectedCategoryFilterChanged(Category value) => ApplyFilter();

        partial void OnSelectedAccountFilterChanged(Account value) => ApplyFilter();

        public ObservableCollection<Budget> Budgets { get; } = new ObservableCollection<Budget>();

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public BudgetsViewModel()
        {
            LoadBudgets();
            LoadFilterCollections();
        }

        [RelayCommand]
        public void EditBudget()
        {
            if (SelectedBudget == null)
            {
                return;
            }
            var budgetEditorWindow = new BudgetEditorWindow(SelectedBudget);

            if (budgetEditorWindow.ShowDialog() == true)
            {
                LoadBudgets();
            }
        }

        [RelayCommand]
        private void AddBudget()
        {
            var budgetEditorWindow = new BudgetEditorWindow(null);

            if (budgetEditorWindow.ShowDialog() == true)
            {
                LoadBudgets();
            }
        }

        private void LoadBudgets()
        {
            _context = new FinTrackContext();
            _budgetService = new BudgetService(_context);
            Budgets.Clear();
            var budgets = _context.Budgets
                .Include(r => r.Category)
                .Include(r => r.Account)
                .ToList();
            foreach (var budget in budgets)
            {
                budget.Spent = _budgetService.GetSpentAmount(budget);
                budget.IsExceeded = _budgetService.IsLimitExceeded(budget);
                budget.Remaining=_budgetService.GetRemainingAmount(budget);
                Budgets.Add(budget);
            }
        }

        private void ApplyFilter()
        {
            var query = _context.Budgets.AsQueryable();

            if(StartOfPeriodFilter != default || EndOfPeriodFilter != default)
            {
                var start = StartOfPeriodFilter == default
                    ? DateTime.MinValue
                    :StartOfPeriodFilter.Date;
                var end = EndOfPeriodFilter == default
                    ? DateTime.MinValue
                    : EndOfPeriodFilter.Date;
                query = query.Where(c => c.StartOfPeriod.Date <= end && c.EndOfPeriod.Date >= start);
            }


            if (decimal.TryParse(MinSumFilter, out decimal MinSumDecimal))
            {
                query = query.Where(c => c.LimitAmount >= MinSumDecimal);
            }

            if (decimal.TryParse(MaxSumFilter, out decimal MaxSumDecimal))
            {
                query = query.Where(c => c.LimitAmount <= MaxSumDecimal);
            }

            if (SelectedCategoryFilter != null && SelectedCategoryFilter.Id != -1)
            {
                query = query.Where(c => c.CategoryId == SelectedCategoryFilter.Id
                && c.Category.Type==TypeCategory.Расход);
            }

            if (SelectedAccountFilter != null && SelectedAccountFilter.Id != -1)
            {
                query = query.Where(c => c.AccountId == SelectedAccountFilter.Id);
            }

            var filteredBudgets = query
                .Include(r => r.Category)
                .Include(r => r.Account)
                .ToList();

            Budgets.Clear();
            foreach (var budget in filteredBudgets)
                Budgets.Add(budget);
        }

        private void LoadFilterCollections()
        {
            Categories.Clear();
            var noCategory = new Category();
            noCategory.Name = "Все категории";
            noCategory.Id = -1;
            Categories.Add(noCategory);
            var categories = _context.Categories.Where(n => n.ParentCategoryId == null && n.Type == TypeCategory.Расход).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategoryFilter = noCategory;

            Accounts.Clear();
            var noAccount = new Account();
            noAccount.Name = "Все счета";
            noAccount.Id = -1;
            Accounts.Add(noAccount);
            var accounts = _context.Accounts.Where(c => c.Type != TypeAccount.Финансовая_цель).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            SelectedAccountFilter = noAccount;
        }
    }
}
