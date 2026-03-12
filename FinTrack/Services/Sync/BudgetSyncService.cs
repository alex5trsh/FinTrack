using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync
{
    public class BudgetSyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public BudgetSyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task SyncDeletedBudgetsAsync()
        {
            var unsynced = _context.Budgets.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState == SyncState.Удалено
                && ((c.AccountId == null) == (c.ServerAccountId == null))
                && ((c.CategoryId == null) == (c.ServerCategoryId == null))).ToList();

            foreach (var budget in unsynced)
            {
                try
                {
                    await SyncDeletedAsync(budget);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task SyncCreatedBudgetsAsync()
        {
            var unsynced = _context.Budgets.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState != SyncState.Синхронизировано
                && ((c.AccountId == null) == (c.ServerAccountId == null))
                && ((c.CategoryId == null) == (c.ServerCategoryId == null))).ToList();

            foreach (var budget in unsynced)
            {
                try
                {
                    switch (budget.SyncState)
                    {
                        case SyncState.Добавлено:

                            await SyncCreatedAsync(budget);
                            break;

                        case SyncState.Обновлено:

                            await SyncUpdatedAsync(budget);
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

        private async Task SyncCreatedAsync(Budget budget)
        {
            var createBudget = new BudgetDTO
            {
                ServerId = budget.ServerId,
                ServerUserId = budget.ServerUserId,
                ServerCategoryId = budget.ServerCategoryId,
                ServerAccountId = budget.ServerAccountId,
                StartOfPeriod = budget.StartOfPeriod,
                EndOfPeriod = budget.EndOfPeriod,
                LimitAmount = budget.LimitAmount
            };
            var createResponse = await _client.PostAsJsonAsync("api/budget", createBudget);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverBudget = await createResponse.Content.ReadFromJsonAsync<BudgetDTO>();
                if (serverBudget != null)
                {
                    budget.ServerId = serverBudget.ServerId;
                    budget.SyncState = SyncState.Синхронизировано;
                }
            }
        }

        private async Task SyncUpdatedAsync(Budget budget)
        {
            var updateBudget = new BudgetDTO
            {
                ServerId = budget.ServerId,
                ServerUserId = budget.ServerUserId,
                ServerCategoryId = budget.ServerCategoryId,
                ServerAccountId = budget.ServerAccountId,
                StartOfPeriod = budget.StartOfPeriod,
                EndOfPeriod = budget.EndOfPeriod,
                LimitAmount = budget.LimitAmount
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/budget/{budget.ServerId}",
                updateBudget);
            if (updateResponse.IsSuccessStatusCode)
            {
                budget.SyncState = SyncState.Синхронизировано;
            }
        }

        private async Task SyncDeletedAsync(Budget budget)
        {
            var deleteResponse = await _client.DeleteAsync($"api/budget/{budget.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.Budgets.Remove(budget);
            }
        }
    }
}
