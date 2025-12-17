using Azure;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using FinTrack.Views;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.TextFormatting;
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
        private DateTime _startDateFilter = Session.CurrentUserDateOfRegistration;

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
        private bool _isVisibleNoChartText;

        partial void OnSelectedTypeFilterChanged(string value) => ApplyFilter();

        partial void OnStartDateFilterChanged(DateTime value) => ApplyFilter();

        partial void OnEndDateFilterChanged(DateTime value) => ApplyFilter();

        partial void OnMinSumFilterChanged(string? value) => ApplyFilter();

        partial void OnMaxSumFilterChanged(string? value) => ApplyFilter();

        partial void OnSelectedCategoryFilterChanged(Category value) => ApplyFilter();

        partial void OnSelectedAccountFilterChanged(Account value) => ApplyFilter();

        public ObservableCollection<Operation> Operations { get; } = new ObservableCollection<Operation>();

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();       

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
                .Where(c => c.UserId == Session.CurrentUserId)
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
            var categories = context.Categories.Where(n => n.UserId == Session.CurrentUserId && n.ParentCategoryId == null).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategoryFilter= noCategory;

            Accounts.Clear();
            var noAccount = new Account { Name = "Все счета" };
            Accounts.Add(noAccount);
            var accounts = context.Accounts.Where(c => c.UserId == Session.CurrentUserId && c.IsActive==true).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            SelectedAccountFilter = noAccount;
        }

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.Operations.Where(c => c.UserId == Session.CurrentUserId).AsQueryable();

            switch (SelectedTypeFilter)
            {
                case "Income":
                    query = query.Where(c => c.Type == TypeOperation.Доход);
                    break;
                case "Expense":
                    query = query.Where(c => c.Type == TypeOperation.Расход);
                    break;
                case "Transfer":
                    query = query.Where(c => c.Type == TypeOperation.Перевод);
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

            var data = _reportService.GetCategoryPieData(start, end, null, null, TypeOperation.Расход);

            PieSeries = data
                .Select((d, i) => new PieSeries<double>
                {
                    Name = d.CategoryName,
                    Values = new double[] { (double)d.TotalAmount },
                    Fill = ChartColorService.GetColor(i)
                })
                .ToArray();
          
            //int i = 0;
            //foreach(var d in data)
            //{
            //    PieSeries.Add( new PieSeries<double>
            //    {
            //        Name = d.CategoryName,
            //        Values = new double[] { (double)d.TotalAmount },
            //        Fill = ChartColorService.GetColor(i)
            //    });
            //    i++;
            //}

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
