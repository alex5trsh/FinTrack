using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Core.Budgets;
using FinTrack.Views;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace FinTrack.ViewModels
{
    public partial class BudgetsViewModel: ObservableObject
    {
        [ObservableProperty]
        private Budget _selectedBudget;

        [ObservableProperty]
        private DateTime _startOfPeriodFilter = Session.CurrentUserCreatedAt;

        [ObservableProperty]
        private DateTime _endOfPeriodFilter=DateTime.Today.AddYears(1);

        [ObservableProperty]
        private string _minSumFilter;

        [ObservableProperty]
        private string _maxSumFilter;

        [ObservableProperty]
        private Category _selectedCategoryFilter;

        [ObservableProperty]
        private FamilyMember _selectedFamilyMemberFilter;

        [ObservableProperty]
        private Account _selectedAccountFilter;

        private BudgetService _budgetService;

        private List<Budget> _allBudgets = new();

        partial void OnStartOfPeriodFilterChanged(DateTime value) => ApplyFilter();

        partial void OnEndOfPeriodFilterChanged(DateTime value) => ApplyFilter();

        partial void OnMinSumFilterChanged(string value) => ApplyFilter();

        partial void OnMaxSumFilterChanged(string value) => ApplyFilter();

        partial void OnSelectedCategoryFilterChanged(Category value) => ApplyFilter();

        partial void OnSelectedAccountFilterChanged(Account value) => ApplyFilter();

        partial void OnSelectedFamilyMemberFilterChanged(FamilyMember value) => ApplyFilter();

        public ObservableCollection<Budget> Budgets { get; } = new ObservableCollection<Budget>();

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public ObservableCollection<FamilyMember> FamilyMembers { get; } = new ObservableCollection<FamilyMember>();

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
            using var context = new FinTrackContext();
            _budgetService = new BudgetService(context);
            Budgets.Clear();
            _allBudgets = context.Budgets
                .Include(r => r.Category)
                .Include(r => r.Account)
                .Include(a => a.FamilyMember)
                .ThenInclude(fm => fm.User)
                .Where(r => r.FamilyMember.FamilyId == Session.CurrentFamilyId 
                && r.SyncState != SyncState.Deleted)
                .ToList();

            var sortedBudgets = _allBudgets
                .OrderBy(r =>
                {
                    if (r.StartOfPeriod <= DateTime.Today && r.EndOfPeriod >= DateTime.Today)
                        return 0;
                    if (r.StartOfPeriod > DateTime.Today)
                        return 1;
                    
                    return 2;
                })
                .ThenByDescending(r => r.StartOfPeriod)
                .ToList();

            foreach (var budget in sortedBudgets)
            {
                budget.Spent = _budgetService.GetSpentAmount(budget);
                budget.IsExceeded = _budgetService.IsLimitExceeded(budget);
                budget.Remaining = _budgetService.GetRemainingAmount(budget);
                Budgets.Add(budget);
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<Budget> filtered = _allBudgets;

            if(StartOfPeriodFilter != default || EndOfPeriodFilter != default)
            {
                var start = StartOfPeriodFilter == default
                    ? DateTime.MinValue
                    :StartOfPeriodFilter.Date;
                var end = EndOfPeriodFilter == default
                    ? DateTime.MinValue
                    : EndOfPeriodFilter.Date;
                filtered = filtered.Where(c => c.StartOfPeriod.Date <= end && c.EndOfPeriod.Date >= start);
            }


            if (decimal.TryParse(MinSumFilter, out decimal MinSumDecimal))
            {
                filtered = filtered.Where(c => c.LimitAmount >= MinSumDecimal);
            }

            if (decimal.TryParse(MaxSumFilter, out decimal MaxSumDecimal))
            {
                filtered = filtered.Where(c => c.LimitAmount <= MaxSumDecimal);
            }

            if (SelectedCategoryFilter != null && SelectedCategoryFilter.Id != 0)
            {
                filtered = filtered.Where(c => c.CategoryId == SelectedCategoryFilter.Id
                && c.Category.Type==TypeCategory.Expense);
            }

            if (SelectedAccountFilter != null && SelectedAccountFilter.Id != 0)
            {
                filtered = filtered.Where(c => c.AccountId == SelectedAccountFilter.Id);
            }

            if (SelectedFamilyMemberFilter != null && SelectedFamilyMemberFilter.Id != 0)
            {
                filtered = filtered.Where(c => c.FamilyMemberId == SelectedFamilyMemberFilter.Id);
            }

            var sortedBudgets = filtered
                .OrderBy(r =>
                {
                    if (r.StartOfPeriod <= DateTime.Today && r.EndOfPeriod >= DateTime.Today)
                        return 0;
                    if (r.StartOfPeriod > DateTime.Today)
                        return 1;
                    
                    return 2;
                })
                .ThenByDescending(r => r.StartOfPeriod)
                .ToList();

            Budgets.Clear();
            foreach (var budget in sortedBudgets)
            {
                Budgets.Add(budget);
            }
        }

        private void LoadFilterCollections()
        {
            using var context = new FinTrackContext();
            Categories.Clear();
            var noCategory = new Category { Name = "Все категории" };
            Categories.Add(noCategory);
            var categories = context.Categories.Where(n => n.FamilyId == Session.CurrentFamilyId 
            && n.ParentCategoryId == null
            && n.Type == TypeCategory.Expense
            && n.SyncState != SyncState.Deleted).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategoryFilter = noCategory;

            Accounts.Clear();
            var noAccount = new Account { Name = "Все счета" };
            Accounts.Add(noAccount);
            var accounts = context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId 
            &&  c.Type != TypeAccount.FinancialGoal
            && c.SyncState != SyncState.Deleted).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            SelectedAccountFilter = noAccount;

            FamilyMembers.Clear();
            var noUser = new User { Name = "Все члены семьи" };
            var noFamilyMember = new FamilyMember { User = noUser };
            FamilyMembers.Add(noFamilyMember);
            var familyMembers = context.FamilyMembers.Include(a => a.User)
                .Where(c => c.FamilyId == Session.CurrentFamilyId).ToList();
            foreach (var familyMember in familyMembers)
            {
                FamilyMembers.Add(familyMember);
            }

            SelectedFamilyMemberFilter = noFamilyMember;
        }
    }
}
