using Azure;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Views;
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
        [ObservableProperty]
        private Operation _selectedOperation;

        [ObservableProperty]
        private DateTime _date;

        [ObservableProperty]
        private TypeOperation _type;

        [ObservableProperty]
        private Category _category;

        [ObservableProperty]
        private Account _accountFrom;

        [ObservableProperty]
        private Account _accountTo;

        [ObservableProperty]
        private decimal _sum;

        [ObservableProperty]
        private string _description;

        [ObservableProperty]
        private string _selectedTypeFilter = "All";

        [ObservableProperty]
        private DateTime _startDateFilter = Session.CurrentUser.DateOfRegistration;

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

        private FinTrackContext _context;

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
            }
        }

        [RelayCommand]
        private void AddOperation()
        {
            var operationEditorWindow = new OperationEditorWindow(null);

            if (operationEditorWindow.ShowDialog() == true)
            {
                LoadOperations();
            }
        }

        private void LoadOperations()
        {
            _context = new FinTrackContext();
            Operations.Clear();
            var operations = _context.Operations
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
            Categories.Clear();
            var noCategory = new Category();
            noCategory.Name = "Все категории";
            noCategory.Id = -1;
            Categories.Add(noCategory);
            var categories = _context.Categories.Where(n => n.ParentCategoryId == null).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategoryFilter= noCategory;

            Accounts.Clear();
            var noAccount = new Account();
            noAccount.Name = "Все счета";
            noAccount.Id = -1;
            Accounts.Add(noAccount);
            var accounts = _context.Accounts.ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            SelectedAccountFilter = noAccount;
        }

        private void ApplyFilter()
        {
            var query = _context.Operations.AsQueryable();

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

            if (decimal.TryParse(MinSumFilter, out decimal MinSumDecimal))
            {
                query = query.Where(c => c.Sum >= MinSumDecimal);
            }

            if (decimal.TryParse(MaxSumFilter, out decimal MaxSumDecimal))
            {
                if (MaxSumDecimal < MinSumDecimal)
                {
                    return;
                }
                query = query.Where(c => c.Sum <= MaxSumDecimal);
            }

            if(SelectedCategoryFilter != null && SelectedCategoryFilter.Id != -1)
            {
                query = query.Where(c => c.CategoryId == SelectedCategoryFilter.Id
                || c.Category.ParentCategoryId == SelectedCategoryFilter.Id);
            }

            if (SelectedAccountFilter != null && SelectedAccountFilter.Id != -1)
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
    }
}
