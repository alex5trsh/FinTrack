using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class FinancialGoalPushService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public FinancialGoalPushService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task PushDeletedFinancialGoalsAsync()
        {
            var unsynced = _context.FinancialGoals.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState == SyncState.Удалено
                && (c.AccountId == 0 || c.ServerAccountId != 0)).ToList();

            foreach (var financialGoal in unsynced)
            {
                try
                {
                    await PushDeletedAsync(financialGoal);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();

            }
        }

        public async Task PushCreatedFinancialGoalsAsync()
        {
            var unsynced = _context.FinancialGoals.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState != SyncState.Синхронизировано
                && (c.AccountId == 0 || c.ServerAccountId != 0)).ToList();

            foreach (var financialGoal in unsynced)
            {
                try
                {
                    switch (financialGoal.SyncState)
                    {
                        case SyncState.Добавлено:

                            await PushCreatedAsync(financialGoal);
                            break;

                        case SyncState.Обновлено:

                            await PushUpdatedAsync(financialGoal);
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

        private async Task PushCreatedAsync(FinancialGoal financialGoal)
        {
            if (financialGoal.ServerAccountId == null)
            {
                return;
            }
            var createFinancialGoal = new FinancialGoalDTO
            {
                ServerId = financialGoal.ServerId,
                ServerUserId = financialGoal.ServerUserId,
                ServerAccountId = financialGoal.ServerAccountId.Value,
                Name = financialGoal.Name,
                DateOfStart = financialGoal.DateOfStart,
                DateOfEnd = financialGoal.DateOfEnd,
                Sum = financialGoal.Sum,
                Status = financialGoal.Status,
                Description = financialGoal.Description
            };
            var createResponse = await _client.PostAsJsonAsync("api/financialGoal", createFinancialGoal);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverFinancialGoal = await createResponse.Content.ReadFromJsonAsync<FinancialGoalDTO>();
                if (serverFinancialGoal != null)
                {
                    financialGoal.ServerId = serverFinancialGoal.ServerId;
                    financialGoal.SyncState = SyncState.Синхронизировано;
                }
            }
        }

        private async Task PushUpdatedAsync(FinancialGoal financialGoal)
        {
            if (financialGoal.ServerAccountId == null)
            {
                return;
            }

            var updateFinancialGoal = new FinancialGoalDTO
            {
                ServerId = financialGoal.ServerId,
                ServerUserId = financialGoal.ServerUserId,
                ServerAccountId = financialGoal.ServerAccountId.Value,
                Name = financialGoal.Name,
                DateOfStart = financialGoal.DateOfStart,
                DateOfEnd = financialGoal.DateOfEnd,
                Sum = financialGoal.Sum,
                Status = financialGoal.Status,
                Description = financialGoal.Description
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/financialGoal/{financialGoal.ServerId}",
                updateFinancialGoal);
            if (updateResponse.IsSuccessStatusCode)
            {
                financialGoal.SyncState = SyncState.Синхронизировано;
            }
        }

        private async Task PushDeletedAsync(FinancialGoal financialGoal)
        {
            var deleteResponse = await _client.DeleteAsync($"api/financialGoal/{financialGoal.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.FinancialGoals.Remove(financialGoal);
            }
        }
    }
}
