using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync
{
    public class InitialSyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        private Dictionary<int, int> _accountMap;

        private Dictionary<int, int> _categoryMap;

        public InitialSyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task SyncAllAsync()
        {
            await SyncAccounts();
            await SyncCategories();
            await SyncBudgets();
            await SyncReminders();
            await SyncFinancialGoals();
            await SyncOperations();
        }

        private async Task SyncAccounts()
        {
            var response = await _client.GetAsync($"api/account/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
                return;

            var accounts = await response.Content.ReadFromJsonAsync<List<AccountDTO>>();

            foreach (var acc in accounts)
            {
                var local = new Account
                {
                    ServerId = acc.ServerId,
                    UserId = Session.CurrentUserId,
                    ServerUserId = acc.ServerUserId,
                    Name = acc.Name,
                    Type = acc.Type,
                    CurrentBalance = acc.CurrentBalance,
                    IsActive = acc.IsActive,
                    SyncState = SyncState.Синхронизировано
                };

                _context.Accounts.Add(local);
            }

            await _context.SaveChangesAsync();

            _accountMap = await _context.Accounts.Where(c => c.UserId == Session.CurrentUserId && c.ServerId != null)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);
        }

        private async Task SyncCategories()
        {
            var response = await _client.GetAsync($"api/category/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
                return;

            var categories = await response.Content.ReadFromJsonAsync<List<CategoryDTO>>();

            foreach (var category in categories)
            {
                var local = new Category
                {
                    ServerId = category.ServerId,
                    UserId = Session.CurrentUserId,
                    ServerUserId = category.ServerUserId,
                    ServerParentCategoryId = category.ServerParentCategoryId,
                    Name = category.Name,
                    Type = category.Type,
                    SyncState = SyncState.Синхронизировано
                };

                _context.Categories.Add(local);
            }

            await _context.SaveChangesAsync();

            _categoryMap = await _context.Categories.Where(c => c.UserId == Session.CurrentUserId && c.ServerId != null)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);

            var locals = await _context.Categories
                .Where(c => c.ServerParentCategoryId != null)
                .ToListAsync();

            foreach (var category in locals)
            {
                category.ParentCategoryId = _categoryMap[category.ServerParentCategoryId.Value];
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncBudgets()
        {
            var response = await _client.GetAsync($"api/budget/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
                return;

            var budgets = await response.Content.ReadFromJsonAsync<List<BudgetDTO>>();

            foreach (var budget in budgets)
            {
                int? categoryId = null;
                int? accountId = null;
                if (budget.ServerCategoryId != null)
                {
                    categoryId = _categoryMap[budget.ServerCategoryId.Value];
                }
                if (budget.ServerAccountId != null)
                {
                    accountId = _accountMap[budget.ServerAccountId.Value];
                }
                var local = new Budget
                {
                    ServerId = budget.ServerId,
                    UserId= Session.CurrentUserId,
                    ServerUserId = budget.ServerUserId,
                    CategoryId = categoryId,
                    ServerCategoryId = budget.ServerCategoryId,
                    AccountId = accountId,
                    ServerAccountId = budget.ServerAccountId,
                    StartOfPeriod = budget.StartOfPeriod,
                    EndOfPeriod = budget.EndOfPeriod,
                    LimitAmount = budget.LimitAmount,
                    SyncState = SyncState.Синхронизировано
                };


                _context.Budgets.Add(local);
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncReminders()
        {
            var response = await _client.GetAsync($"api/reminder/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
                return;

            var reminders = await response.Content.ReadFromJsonAsync<List<ReminderDTO>>();

            foreach (var reminder in reminders)
            {
                int? categoryId = null;
                int? accountId = null;
                if (reminder.ServerCategoryId != null)
                {
                    categoryId = _categoryMap[reminder.ServerCategoryId.Value];
                }
                if (reminder.ServerAccountId != null)
                {
                    accountId = _accountMap[reminder.ServerAccountId.Value];
                }

                var local = new Reminder
                {
                    ServerId = reminder.ServerId,
                    UserId = Session.CurrentUserId,
                    ServerUserId = reminder.ServerUserId,
                    AccountId = accountId,
                    ServerAccountId = reminder.ServerAccountId,
                    CategoryId = categoryId,
                    ServerCategoryId = reminder.ServerCategoryId,
                    Type = reminder.Type,
                    Text = reminder.Text,
                    Date = reminder.Date,
                    Time = reminder.Time,
                    IsComplete = reminder.IsComplete,
                    SyncState = SyncState.Синхронизировано
                };

                _context.Reminders.Add(local);
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncFinancialGoals()
        {
            var response = await _client.GetAsync($"api/financialGoal/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
                return;

            var financialGoals = await response.Content.ReadFromJsonAsync<List<FinancialGoalDTO>>();

            foreach (var financialGoal in financialGoals)
            {
                var accountId = _accountMap[financialGoal.ServerAccountId];

                var local = new FinancialGoal
                {
                    ServerId = financialGoal.ServerId,
                    UserId = Session.CurrentUserId,
                    ServerUserId = financialGoal.ServerUserId,
                    AccountId = accountId,
                    ServerAccountId = financialGoal.ServerAccountId,
                    Name = financialGoal.Name,
                    DateOfStart = financialGoal.DateOfStart,
                    DateOfEnd = financialGoal.DateOfEnd,
                    Sum = financialGoal.Sum,
                    Status = financialGoal.Status,
                    Description = financialGoal.Description,
                    SyncState = SyncState.Синхронизировано
                };

                _context.FinancialGoals.Add(local);
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncOperations()
        {
            var response = await _client.GetAsync($"api/operation/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
                return;

            var operations = await response.Content.ReadFromJsonAsync<List<OperationDTO>>();

            foreach (var operation in operations)
            {
                int? categoryId = null;
                int? accountFromId = null;
                int? accountToId = null;
                if (operation.ServerCategoryId != null)
                {
                    categoryId = _categoryMap[operation.ServerCategoryId.Value];
                }
                if (operation.ServerAccountFromId != null)
                {
                    accountFromId = _accountMap[operation.ServerAccountFromId.Value];
                }
                if (operation.ServerAccountToId != null)
                {
                    accountToId = _accountMap[operation.ServerAccountToId.Value];
                }

                var local = new Operation
                {
                    ServerId = operation.ServerId,
                    UserId = Session.CurrentUserId,
                    ServerUserId = operation.ServerUserId,
                    Date = operation.Date,
                    Type = operation.Type,
                    CategoryId = categoryId,
                    ServerCategoryId = operation.ServerCategoryId,
                    Sum = operation.Sum,
                    AccountFromId = accountFromId,
                    ServerAccountFromId = operation.ServerAccountFromId,
                    AccountToId = accountToId,
                    ServerAccountToId = operation.ServerAccountToId,
                    Description = operation.Description,
                    SyncState = SyncState.Синхронизировано
                };

                _context.Operations.Add(local);
            }

            await _context.SaveChangesAsync();
        }
    }
}
