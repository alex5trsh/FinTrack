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

namespace FinTrack.ViewModels
{
    public partial class FinancialGoalsViewModel: ObservableObject
    {
        [ObservableProperty]
        private FinancialGoal _selectedFinancialGoal;

        [ObservableProperty]
        private Account _account;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private DateTime _dateOfStart;

        [ObservableProperty]
        private DateTime _dateOfEnd;

        [ObservableProperty]
        private decimal _sum;

        [ObservableProperty]
        private Status _status;

        [ObservableProperty]
        private string? _description;

        [ObservableProperty]
        private string _findFinancialGoal;

        [ObservableProperty]
        private string _selectedStatusFilter = "All";

        [ObservableProperty]
        private DateTime _dateOfStartFilter = Session.CurrentUser.DateOfRegistration;

        [ObservableProperty]
        private DateTime _dateOfEndFilter;

        [ObservableProperty]
        private string _minSumFilter;

        [ObservableProperty]
        private string _maxSumFilter;

        [ObservableProperty]
        private bool _filterByAlphabet;

        private FinTrackContext _context;

        partial void OnFindFinancialGoalChanged(string value) => ApplyFilter();

        partial void OnSelectedStatusFilterChanged(string value) => ApplyFilter();

        partial void OnDateOfStartFilterChanged(DateTime value) => ApplyFilter();

        partial void OnDateOfEndFilterChanged(DateTime value) => ApplyFilter();

        partial void OnMinSumFilterChanged(string value) => ApplyFilter();

        partial void OnMaxSumFilterChanged(string value) => ApplyFilter();

        partial void OnFilterByAlphabetChanged(bool value) => ApplyFilter();

        public ObservableCollection<FinancialGoal> FinancialGoals { get; } = new ObservableCollection<FinancialGoal>();


        public FinancialGoalsViewModel()
        {
            LoadFinancialGoals();
        }

        [RelayCommand]
        public void EditFinancialGoal()
        {
            if (SelectedFinancialGoal == null)
            {
                return;
            }
            var financialGoalEditorWindow = new FinancialGoalEditorWindow(SelectedFinancialGoal);

            if (financialGoalEditorWindow.ShowDialog() == true)
            {
                LoadFinancialGoals();
            }
        }

        [RelayCommand]
        private void AddFinancialGoal()
        {
            var financialGoalEditorWindow = new FinancialGoalEditorWindow(null);

            if (financialGoalEditorWindow.ShowDialog() == true)
            {
                LoadFinancialGoals();
            }
        }

        private void LoadFinancialGoals()
        {
            _context = new FinTrackContext();
            FinancialGoals.Clear();
            var financialGoals = _context.FinancialGoals
                .Include(r => r.Account)
                .ToList();
            foreach (var financialGoal in financialGoals)
            {
                FinancialGoals.Add(financialGoal);
            }
        }

        private void ApplyFilter()
        {
            var query = _context.FinancialGoals.AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindFinancialGoal))
            {
                query = query.Where(c => c.Name.Contains(FindFinancialGoal));
            }

            switch (SelectedStatusFilter)
            {
                case "Achieved":
                    query = query.Where(c => c.Status == Status.Достигнуто);
                    break;
                case "InProccess":
                    query = query.Where(c => c.Status == Status.В_процессе);
                    break;
                case "Paused":
                    query = query.Where(c => c.Status == Status.Приостановлено);
                    break;
                case "Cancelled":
                    query = query.Where(c => c.Status == Status.Отменено);
                    break;
            }

            if(DateOfEndFilter==null)
            {
                query = query.Where(c => c.DateOfStart.Date >= DateOfStartFilter.Date);
            }
            else if (DateOfStartFilter < DateOfEndFilter)
            {
                query = query.Where(c => c.DateOfStart.Date >= DateOfStartFilter.Date && c.DateOfEnd.Date <= DateOfEndFilter.Date);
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

            if (FilterByAlphabet)
                query = query.OrderBy(c => c.Name);

            var filteredFinancialGoals = query
                .Include(r => r.Account)
                .ToList();

            FinancialGoals.Clear();
            foreach (var financialGoal in filteredFinancialGoals)
                FinancialGoals.Add(financialGoal);
        }
    }
}
