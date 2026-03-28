using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.DTO;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Core.Budgets;
using FinTrack.Services.Reports;
using FinTrack.Services.Sync;
using FinTrack.UI;
using FinTrackLibrary.Models.Enums;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class MainPanelViewModel : ObservableObject
    {
        private readonly ReportService _reportService;

        private readonly BudgetService _budgetService;

        private readonly ReminderSyncService _reminderSyncService;

        [ObservableProperty]
        private ISeries[] _pieSeries;

        [ObservableProperty]
        private bool _isVisibleNoChartText;

        [ObservableProperty]
        private bool _isVisibleNoReminderText;

        [ObservableProperty]
        private bool _isVisibleNoBudgetText;

        [ObservableProperty]
        private bool _isVisibleNoFinancialGoalText;

        public ObservableCollection<Reminder> TodayReminders { get; } = new ObservableCollection<Reminder>();

        public ObservableCollection<Budget> ActiveBudgets { get; } = new ObservableCollection<Budget>();

        public ObservableCollection<FinancialGoal> CurrentFinancialGoals { get; } = new ObservableCollection<FinancialGoal>();

        public MainPanelViewModel()
        {           
            _reportService = new ReportService(new FinTrackContext());
            _budgetService = new BudgetService(new FinTrackContext());
            _reminderSyncService = new ReminderSyncService(new FinTrackContext());
            LoadTodayReminders();
            LoadBudgets();
            LoadFinancialGoals();
            LoadPieChart();
        }

        [RelayCommand]
        private async Task ToggleReminderComplete(Reminder reminder)
        {
            if (reminder == null)
                return;
            using var context = new FinTrackContext();
            reminder.SyncState = SyncState.Обновлено;
            context.Reminders.Update(reminder);
            context.SaveChanges();
            await _reminderSyncService.SyncCreatedRemindersAsync();
        }

        private void LoadTodayReminders()
        {
            using var context = new FinTrackContext();
            TodayReminders.Clear();
            var reminders = context.Reminders.Where(c => c.UserId == Session.CurrentUserId && c.Date <= DateTime.Today 
            && c.IsComplete == false)
                .Include(r => r.Account)
                .Include(r => r.Category).ToList();

            var sorted = reminders
                .OrderBy(r => r.Date) 
                .ThenBy(r => r.Time)
                .ToList();

            foreach (var reminder in sorted)
            {
                if (reminder.Account != null && reminder.Account.IsActive == false)
                    continue;
                TodayReminders.Add(reminder);
            }

            if (TodayReminders.Count > 0)
            {
                IsVisibleNoReminderText = false;
            }
            else
            {
                IsVisibleNoReminderText = true;
            }
        }

        private void LoadBudgets()
        {
            using var context = new FinTrackContext();
            ActiveBudgets.Clear();
            var budgets = context.Budgets.Where(c => c.UserId == Session.CurrentUserId && c.StartOfPeriod.Date <= DateTime.Today
            && c.EndOfPeriod.Date >= DateTime.Today)
                .Include(r => r.Category)
                .Include(r => r.Account).ToList();

            foreach (var budget in budgets)
            {
                if (budget.Account != null && budget.Account.IsActive == false)
                    continue;

                budget.Spent = _budgetService.GetSpentAmount(budget);
                budget.IsExceeded = _budgetService.IsLimitExceeded(budget);
                budget.Remaining = _budgetService.GetRemainingAmount(budget);
                ActiveBudgets.Add(budget);
            }

            if (ActiveBudgets.Count > 0)
            {
                IsVisibleNoBudgetText = false;
            }
            else
            {
                IsVisibleNoBudgetText = true;
            }
        }

        private void LoadFinancialGoals()
        {
            using var context = new FinTrackContext();
            CurrentFinancialGoals.Clear();
            var financialGoals = context.FinancialGoals.Where(c => c.UserId == Session.CurrentUserId && c.Status == Status.В_процессе
                && c.Account.IsActive == true && c.DateOfStart.Date <= DateTime.Today &&
                c.DateOfEnd.Date >= DateTime.Today)
                .Include(r => r.Account).ToList();

            foreach (var financialGoal in financialGoals)
            {
                CurrentFinancialGoals.Add(financialGoal);
            }

            if (CurrentFinancialGoals.Count > 0)
            {
                IsVisibleNoFinancialGoalText = false;
            }
            else
            {
                IsVisibleNoFinancialGoalText = true;
            }
        }

        private void LoadPieChart()
        {
            DateTime start = DateTime.Today.AddDays(-6);
            DateTime end = DateTime.Today;

            var data = _reportService.GetCategoryPieData(start, end, 0, 0, TypeOperation.Расход);

            PieSeries = data
                .Select((d,i) => new PieSeries<double>
                {
                    Name = d.CategoryName,
                    Values = new double[] { (double)d.TotalAmount },
                    Fill= ChartColorService.GetColor(i)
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
