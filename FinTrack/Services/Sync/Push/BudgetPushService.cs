using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Budget;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class BudgetPushService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public BudgetPushService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task PushDeletedBudgetsAsync()
        {
            var unsynced = _context.Budgets.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState == SyncState.Deleted
                && c.AccountId == null == (c.ServerAccountId == null)
                && c.CategoryId == null == (c.ServerCategoryId == null)).ToList();

            foreach (var budget in unsynced)
            {
                try
                {
                    await PushDeletedAsync(budget);
                }
                catch
                {
                    return;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task PushCreatedBudgetsAsync()
        {
            var unsynced = _context.Budgets.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState != SyncState.Synchronized
                && c.AccountId == null == (c.ServerAccountId == null)
                && c.CategoryId == null == (c.ServerCategoryId == null)).ToList();

            foreach (var budget in unsynced)
            {
                try
                {
                    switch (budget.SyncState)
                    {
                        case SyncState.Created:

                            await PushCreatedAsync(budget);
                            break;

                        case SyncState.Updated:

                            await PushUpdatedAsync(budget);
                            break;
                    }
                }
                catch
                {
                    return;
                }          
            }
            await _context.SaveChangesAsync();
        }

        private async Task PushCreatedAsync(Budget budget)
        {
            var createBudget = new BudgetDTO
            {
                ServerId = budget.ServerId,
                ServerFamilyMemberId = budget.ServerFamilyMemberId,
                ServerCategoryId = budget.ServerCategoryId,
                ServerAccountId = budget.ServerAccountId,
                StartOfPeriod = budget.StartOfPeriod,
                EndOfPeriod = budget.EndOfPeriod,
                LimitAmount = budget.LimitAmount,
                CreatedAt = budget.CreatedAt,
                UpdatedAt = budget.UpdatedAt
            };
            var createResponse = await _client.PostAsJsonAsync("api/budget", createBudget);
            if (!createResponse.IsSuccessStatusCode)
                return;

            var serverBudget = await createResponse.Content.ReadFromJsonAsync<BudgetDTO>();

            if (serverBudget == null)
                return;

            budget.SyncBudget(serverBudget.ServerId, serverBudget.UpdatedAt);            
        }

        private async Task PushUpdatedAsync(Budget budget)
        {
            var updateBudget = new BudgetDTO
            {
                ServerId = budget.ServerId,
                ServerFamilyMemberId = budget.ServerFamilyMemberId,
                ServerCategoryId = budget.ServerCategoryId,
                ServerAccountId = budget.ServerAccountId,
                StartOfPeriod = budget.StartOfPeriod,
                EndOfPeriod = budget.EndOfPeriod,
                LimitAmount = budget.LimitAmount,
                CreatedAt = budget.CreatedAt,
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/budget",updateBudget);

            if (!updateResponse.IsSuccessStatusCode)
                return;

            var updatedAt = await updateResponse.Content.ReadFromJsonAsync<DateTime?>();

            if (updatedAt == null)
                return;
            budget.SyncBudget(null, updatedAt.Value);
        }

        private async Task PushDeletedAsync(Budget budget)
        {
            var deleteResponse = await _client.DeleteAsync($"api/budget/{budget.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.Budgets.Remove(budget);
            }
        }
    }
}
