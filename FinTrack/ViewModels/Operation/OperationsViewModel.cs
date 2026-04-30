using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Reports;
using FinTrack.UI;
using FinTrack.Views;
using FinTrackLibrary.Models.Enums;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using Operation = FinTrack.Models.Operation;

namespace FinTrack.ViewModels
{
    public partial class OperationsViewModel:ObservableObject
    {
        private readonly ReportService _reportService;

        [ObservableProperty]
        private ISeries[] _pieSeries;

        [ObservableProperty]
        private Operation _selectedOperation;

        [ObservableProperty]
        private string _selectedTypeFilter = "All";

        [ObservableProperty]
        private DateTime _startDateFilter = Session.CurrentUserCreatedAt;

        [ObservableProperty]
        private DateTime _endDateFilter = DateTime.Today;

        [ObservableProperty]
        private string? _minSumFilter;

        [ObservableProperty]
        private string? _maxSumFilter;           

        [ObservableProperty]
        private Category _selectedCategoryFilter;        

        [ObservableProperty]
        private Account _selectedAccountFilter;

        [ObservableProperty]
        private FamilyMember _selectedFamilyMemberFilter;

        [ObservableProperty]
        private bool _isVisibleNoChartText;

        partial void OnSelectedTypeFilterChanged(string value) => ApplyFilter();

        partial void OnStartDateFilterChanged(DateTime value) => ApplyFilter();

        partial void OnEndDateFilterChanged(DateTime value) => ApplyFilter();

        partial void OnMinSumFilterChanged(string? value) => ApplyFilter();

        partial void OnMaxSumFilterChanged(string? value) => ApplyFilter();

        partial void OnSelectedCategoryFilterChanged(Category value) => ApplyFilter();

        partial void OnSelectedAccountFilterChanged(Account value) => ApplyFilter();

        partial void OnSelectedFamilyMemberFilterChanged(FamilyMember value) => ApplyFilter();

        public ObservableCollection<Operation> Operations { get; } = new ObservableCollection<Operation>();

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public ObservableCollection<FamilyMember> FamilyMembers { get; } = new ObservableCollection<FamilyMember>();

        public OperationsViewModel()
        {
            LoadOperations();
            LoadFilterCollections();
            _reportService = new ReportService(new FinTrackContext());
            LoadPieChart();
        }

        [RelayCommand]
        public void EditOperation()
        {
            if (SelectedOperation == null)
            {
                return;
            }
            var operationEditorWindow = new OperationEditorWindow(SelectedOperation);

            if (operationEditorWindow.ShowDialog() == true)
            {
                LoadOperations();
                LoadPieChart();
            }
        }

        [RelayCommand]
        private void AddOperation()
        {
            var operationEditorWindow = new OperationEditorWindow(null);

            if (operationEditorWindow.ShowDialog() == true)
            {
                LoadOperations();
                LoadPieChart();
            }
        }

        private void LoadOperations()
        {
            using var context = new FinTrackContext();
            Operations.Clear();
            var operations = context.Operations
                .Include(a => a.FamilyMember)
                .ThenInclude(fm => fm.User)
                .Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId 
                && c.SyncState != SyncState.Deleted)
                .Include(c => c.Category)
                .ThenInclude(n => n.ParentCategory)
                .Include(b=> b.AccountFrom)
                .Include(r => r.AccountTo)
                .OrderByDescending(o=> o.Date)
                .ToList();
            foreach (var operation in operations)
            {
                Operations.Add(operation);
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
                && n.SyncState != SyncState.Deleted).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategoryFilter= noCategory;

            Accounts.Clear();
            var noAccount = new Account { Name = "Все счета" };
            Accounts.Add(noAccount);
            var accounts = context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId 
                && c.IsActive==true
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

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.Operations
                .Include(a => a.FamilyMember)
                .ThenInclude(fm => fm.User)
                .Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId
                && c.SyncState != SyncState.Deleted).AsQueryable();

            switch (SelectedTypeFilter)
            {
                case "Income":
                    query = query.Where(c => c.Type == TypeOperation.Income);
                    break;
                case "Expense":
                    query = query.Where(c => c.Type == TypeOperation.Expense);
                    break;
                case "Transfer":
                    query = query.Where(c => c.Type == TypeOperation.Transfer);
                    break;
            }

            if (StartDateFilter < EndDateFilter)
            {
                query = query.Where(c => c.Date.Date >= StartDateFilter.Date && c.Date.Date<=EndDateFilter.Date);
            }

            if (StartDateFilter != default || EndDateFilter != default)
            {
                var start = StartDateFilter == default
                    ? DateTime.MinValue
                    : StartDateFilter.Date;
                var end = EndDateFilter == default
                    ? DateTime.MinValue
                    : EndDateFilter.Date;
                query = query.Where(c => c.Date.Date <= end && c.Date.Date >= start);
            }

            if (decimal.TryParse(MinSumFilter, out decimal MinSumDecimal))
            {
                query = query.Where(c => c.Sum >= MinSumDecimal);
            }

            if (decimal.TryParse(MaxSumFilter, out decimal MaxSumDecimal))
            {
                query = query.Where(c => c.Sum <= MaxSumDecimal);
            }

            if (SelectedCategoryFilter != null && SelectedCategoryFilter.Id != 0)
            {
                query = query.Where(c => c.CategoryId == SelectedCategoryFilter.Id
                || c.Category.ParentCategoryId == SelectedCategoryFilter.Id);
            }

            if (SelectedAccountFilter != null && SelectedAccountFilter.Id != 0)
            {
                query = query.Where(c => c.AccountFromId == SelectedAccountFilter.Id 
                || c.AccountToId == SelectedAccountFilter.Id);
            }

            if (SelectedFamilyMemberFilter != null && SelectedFamilyMemberFilter.Id != 0)
            {
                query = query.Where(c => c.FamilyMemberId == SelectedFamilyMemberFilter.Id);
            }

            var filteredOperations = query
                .Include(c => c.Category)
                .Include(b => b.AccountFrom)
                .Include(r => r.AccountTo)
                .OrderByDescending(o => o.Date)
                .ToList();

            Operations.Clear();
            foreach (var operation in filteredOperations)
                Operations.Add(operation);
        }

        private void LoadPieChart()
        {
            DateTime start = DateTime.Today;
            DateTime end = DateTime.Today;

            var data = _reportService.GetCategoryPieData(start, end, 0, 0, Session.CurrentFamilyMemberId, TypeOperation.Expense);

            PieSeries = data
                .Select((d, i) => new PieSeries<double>
                {
                    Name = d.CategoryName,
                    Values = new double[] { (double)d.TotalAmount },
                    Fill = ChartColorService.GetColor(i)
                })
                .ToArray();

            if (data.Count > 0)
            {
                IsVisibleNoChartText = false;
            }
            else
            {
                IsVisibleNoChartText = true;
            }
        }
    }
}
