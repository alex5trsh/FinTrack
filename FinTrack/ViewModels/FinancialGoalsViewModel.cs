using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Views;
using FinTrackLibrary.Models.Enums;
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
        private string _findFinancialGoal;

        [ObservableProperty]
        private string _selectedStatusFilter = "All";

        [ObservableProperty]
        private DateTime _dateOfStartFilter = Session.CurrentUserDateOfRegistration;

        [ObservableProperty]
        private DateTime _dateOfEndFilter = DateTime.Today.AddYears(1);

        [ObservableProperty]
        private string _minSumFilter;

        [ObservableProperty]
        private string _maxSumFilter;

        [ObservableProperty]
        private bool _filterByAlphabet;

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
            using var context = new FinTrackContext();
            FinancialGoals.Clear();
            var financialGoals = context.FinancialGoals
                .Include(r => r.Account)
                .Where(c => c.UserId == Session.CurrentUserId)
                .ToList();

            var sortedFinancialGoals= financialGoals
                .OrderBy(r =>
                {
                    if (r.Status == Status.В_процессе)
                        return 0;
                    if (r.Status == Status.Приостановлено)
                        return 1;
                    if (r.Status == Status.Отменено)
                        return 2;
                    return 3;
                })
                .ThenByDescending(r => r.Sum)
                .ToList();

            foreach (var financialGoal in sortedFinancialGoals)
            {
                FinancialGoals.Add(financialGoal);
            }
        }

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.FinancialGoals.Where(c => c.UserId == Session.CurrentUserId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindFinancialGoal))
            {
                query = query.Where(c =>  c.UserId == Session.CurrentUserId && c.Name.Contains(FindFinancialGoal));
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

            if (DateOfStartFilter != default || DateOfEndFilter != default)
            {
                var start = DateOfStartFilter == default
                    ? DateTime.MinValue
                    : DateOfStartFilter.Date;
                var end = DateOfEndFilter == default
                    ? DateTime.MinValue
                    : DateOfEndFilter.Date;
                query = query.Where(c => c.DateOfStart.Date <= end && c.DateOfEnd.Date >= start);
            }

            if (decimal.TryParse(MinSumFilter, out decimal MinSumDecimal))
            {
                query = query.Where(c => c.Sum >= MinSumDecimal);
            }

            if (decimal.TryParse(MaxSumFilter, out decimal MaxSumDecimal))
            {
                query = query.Where(c => c.Sum <= MaxSumDecimal);
            }

            if (FilterByAlphabet)
                query = query.OrderBy(c => c.Name);

            var filteredFinancialGoals = query
                .Include(r => r.Account)
                .ToList();

            var sortedFinancialGoals = filteredFinancialGoals
                .OrderByDescending(r => r.Status == Status.В_процессе)
                .ThenByDescending(r => r.Sum)
                .ToList();

            FinancialGoals.Clear();
            foreach (var financialGoal in sortedFinancialGoals)
                FinancialGoals.Add(financialGoal);
        }
    }
}
