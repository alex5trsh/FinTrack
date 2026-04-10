using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Account;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class AccountPushService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public AccountPushService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task PushDeletedAccountsAsync()
        {
            var unsynced = _context.Accounts.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState == SyncState.Deleted).ToList();

            foreach (var account in unsynced)
            {
                try
                {
                    await PushDeletedAsync(account);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();
            }         
        }

        public async Task PushCreatedAccountsAsync()
        {
            var unsynced = _context.Accounts.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState != SyncState.Synchronized).ToList();

            foreach (var account in unsynced)
            {
                try
                {
                    switch (account.SyncState)
                    {
                        case SyncState.Created:

                            await PushCreatedAsync(account);
                            break;

                        case SyncState.Updated:

                            await PushUpdatedAsync(account);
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

        private async Task PushCreatedAsync(Account account)
        {
            var createAccount = new AccountDTO
            {
                ServerId = account.ServerId,
                ServerFamilyMemberId = account.ServerFamilyMemberId,
                Name = account.Name,
                Type = account.Type,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt
            };
            var createResponse = await _client.PostAsJsonAsync("api/account", createAccount);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverAccount = await createResponse.Content.ReadFromJsonAsync<AccountDTO>();
                if (serverAccount != null)
                {
                    account.ServerId = serverAccount.ServerId;
                    account.SyncState = SyncState.Synchronized;

                    var budgets = _context.Budgets.Where(b => b.CategoryId == account.Id
                        && b.FamilyMemberId == Session.CurrentFamilyMemberId);
                    foreach (var budget in budgets)
                        budget.ServerAccountId = account.ServerId;

                    var reminders = _context.Reminders.Where(r => r.AccountId == account.Id
                        && r.FamilyMemberId == Session.CurrentFamilyMemberId);
                    foreach (var reminder in reminders)
                        reminder.ServerAccountId = account.ServerId;

                    var financialGoal = _context.FinancialGoals.FirstOrDefault(r => r.AccountId == account.Id
                        && r.FamilyMemberId == Session.CurrentFamilyMemberId);
                    if (financialGoal != null)
                    {
                        financialGoal.ServerAccountId = account.ServerId;
                    }
                }
            }
        }

        private async Task PushUpdatedAsync(Account account)
        {
            var updateAccount = new AccountDTO
            {
                ServerId = account.ServerId,
                ServerFamilyMemberId = account.ServerFamilyMemberId,
                Name = account.Name,
                Type = account.Type,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/account/{account.ServerId}",
                updateAccount);
            if (updateResponse.IsSuccessStatusCode)
            {
                account.SyncState = SyncState.Synchronized;
            }
        }

        private async Task PushDeletedAsync(Account account)
        {
            var deleteResponse = await _client.DeleteAsync($"api/account/{account.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                var budgets = _context.Budgets
                    .Where(b => b.AccountId == account.Id && b.FamilyMemberId == Session.CurrentFamilyMemberId)
                    .ToList();

                var reminders = _context.Reminders
                    .Where(r => r.AccountId == account.Id && r.FamilyMemberId == Session.CurrentFamilyMemberId)
                    .ToList();

                var goal = _context.FinancialGoals
                    .Where(r => r.AccountId == account.Id && r.FamilyMemberId == Session.CurrentFamilyMemberId)
                    .First();

                _context.Budgets.RemoveRange(budgets);
                _context.Reminders.RemoveRange(reminders);
                _context.FinancialGoals.Remove(goal);
                _context.Accounts.Remove(account);
            }
        }
    }
}
