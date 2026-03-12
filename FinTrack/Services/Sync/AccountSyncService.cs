using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services.Sync
{
    public class AccountSyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public AccountSyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task SyncDeletedAccountsAsync()
        {
            var unsynced = _context.Accounts.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState == SyncState.Удалено).ToList();

            foreach (var account in unsynced)
            {
                try
                {
                    await SyncDeletedAsync(account);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();
            }         
        }

        public async Task SyncCreatedAccountsAsync()
        {
            var unsynced = _context.Accounts.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState != SyncState.Синхронизировано).ToList();

            foreach (var account in unsynced)
            {
                try
                {
                    switch (account.SyncState)
                    {
                        case SyncState.Добавлено:

                            await SyncCreatedAsync(account);
                            break;

                        case SyncState.Обновлено:

                            await SyncUpdatedAsync(account);
                            break;
                    }
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();
            }
        }

        private async Task SyncCreatedAsync(Account account)
        {
            var createAccount = new AccountDTO
            {
                ServerId = account.ServerId,
                ServerUserId = account.ServerUserId,
                Name = account.Name,
                Type = account.Type,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive
            };
            var createResponse = await _client.PostAsJsonAsync("api/account", createAccount);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverAccount = await createResponse.Content.ReadFromJsonAsync<AccountDTO>();
                if (serverAccount != null)
                {
                    account.ServerId = serverAccount.ServerId;
                    account.SyncState = SyncState.Синхронизировано;

                    var budgets = _context.Budgets.Where(b => b.CategoryId == account.Id
                        && b.UserId == Session.CurrentUserId);
                    foreach (var budget in budgets)
                        budget.ServerAccountId = account.ServerId;

                    var reminders = _context.Reminders.Where(r => r.AccountId == account.Id
                        && r.UserId == Session.CurrentUserId);
                    foreach (var reminder in reminders)
                        reminder.ServerAccountId = account.ServerId;

                    var financialGoal = _context.FinancialGoals.FirstOrDefault(r => r.AccountId == account.Id
                        && r.UserId == Session.CurrentUserId);
                    if (financialGoal != null)
                    {
                        financialGoal.ServerAccountId = account.ServerId;
                    }
                }
            }
        }

        private async Task SyncUpdatedAsync(Account account)
        {
            var updateAccount = new AccountDTO
            {
                ServerId = account.ServerId,
                ServerUserId = account.ServerUserId,
                Name = account.Name,
                Type = account.Type,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/account/{account.ServerId}",
                updateAccount);
            if (updateResponse.IsSuccessStatusCode)
            {
                account.SyncState = SyncState.Синхронизировано;
            }
        }

        private async Task SyncDeletedAsync(Account account)
        {
            var deleteResponse = await _client.DeleteAsync($"api/account/{account.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                var budgets = _context.Budgets
                    .Where(b => b.AccountId == account.Id && b.UserId == Session.CurrentUserId)
                    .ToList();

                var reminders = _context.Reminders
                    .Where(r => r.AccountId == account.Id && r.UserId == Session.CurrentUserId)
                    .ToList();

                var goal = _context.FinancialGoals
                    .Where(r => r.AccountId == account.Id && r.UserId == Session.CurrentUserId)
                    .First();

                _context.Budgets.RemoveRange(budgets);
                _context.Reminders.RemoveRange(reminders);
                _context.FinancialGoals.Remove(goal);
                _context.Accounts.Remove(account);
            }
        }
    }
}
