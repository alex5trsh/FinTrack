using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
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
    public partial class RemindersViewModel: ObservableObject
    {
        [ObservableProperty]
        private Reminder _selectedReminder;

        [ObservableProperty]
        private DateTime _startDateFilter = Session.CurrentUserDateOfRegistration;

        [ObservableProperty]
        private DateTime _endDateFilter = DateTime.Today.AddYears(1);

        [ObservableProperty]
        private Category _selectedCategoryFilter;

        [ObservableProperty]
        private Account _selectedAccountFilter;

        [ObservableProperty]
        private string _findReminder;

        partial void OnStartDateFilterChanged(DateTime value) => ApplyFilter();

        partial void OnEndDateFilterChanged(DateTime value) => ApplyFilter();

        partial void OnSelectedCategoryFilterChanged(Category value) => ApplyFilter();

        partial void OnSelectedAccountFilterChanged(Account value) => ApplyFilter();

        partial void OnFindReminderChanged(string value) => ApplyFilter();

        public ObservableCollection<Reminder> Reminders { get; } = new ObservableCollection<Reminder>();

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public RemindersViewModel()
        {
            LoadReminders();
            LoadFilterCollections();
        }

        [RelayCommand]
        public void EditReminder()
        {
            if (SelectedReminder == null)
            {
                return;
            }
            var reminderEditorWindow = new ReminderEditorWindow(SelectedReminder);

            if (reminderEditorWindow.ShowDialog() == true)
            {
                LoadReminders();
            }
        }

        [RelayCommand]
        private void AddReminder()
        {
            var reminderEditorWindow = new ReminderEditorWindow(null);

            if (reminderEditorWindow.ShowDialog() == true)
            {
                LoadReminders();
            }
        }

        private void LoadReminders()
        {
            using var context = new FinTrackContext();
            Reminders.Clear();
            var reminders = context.Reminders
                .Include(r => r.Category)
                .Include(r => r.Account)
                .Where(c => c.UserId == Session.CurrentUserId) 
                .ToList();

            var sortedReminders = reminders
                .OrderBy(r => r.IsComplete)
                .ThenBy(r => r.Date)
                .ThenBy(r => r.Time)
                .ToList();

            foreach (var reminder in sortedReminders)
            {
                Reminders.Add(reminder);
            }
        }

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.Reminders.Where(c => c.UserId == Session.CurrentUserId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindReminder))
            {
                query = query.Where(c => c.Text.Contains(FindReminder));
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

            if (SelectedCategoryFilter != null && SelectedCategoryFilter.Id != 0)
            {
                query = query.Where(c => c.CategoryId == SelectedCategoryFilter.Id
                && c.Category.Type == TypeCategory.Расход);
            }

            if (SelectedAccountFilter != null && SelectedAccountFilter.Id != 0)
            {
                query = query.Where(c => c.AccountId == SelectedAccountFilter.Id);
            }

            var filteredReminders = query
                .Include(r => r.Category)
                .Include(r => r.Account)
                .ToList();

            var sortedReminders = filteredReminders
                .OrderBy(r => r.IsComplete)
                .ThenBy(r => r.Date)
                .ThenBy(r => r.Time)
                .ToList();

            Reminders.Clear();
            foreach (var reminder in sortedReminders)
            {
                Reminders.Add(reminder);
            }
        }

        private void LoadFilterCollections()
        {
            using var context = new FinTrackContext();
            Categories.Clear();
            var noCategory = new Category { Name = "Все категории" };
            Categories.Add(noCategory);
            var categories = context.Categories.Where(n => n.UserId == Session.CurrentUserId && 
            n.ParentCategoryId == null &&
            n.Type == TypeCategory.Расход).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategoryFilter = noCategory;

            Accounts.Clear();
            var noAccount = new Account { Name = "Все счета" };
            Accounts.Add(noAccount);
            var accounts = context.Accounts.Where(c => c.UserId == Session.CurrentUserId  &&
            c.Type != TypeAccount.Финансовая_цель).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            SelectedAccountFilter = noAccount;
        }
    }
}
