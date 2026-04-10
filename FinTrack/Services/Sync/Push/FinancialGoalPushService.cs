using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.FinancialGoal;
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
            var unsynced = _context.FinancialGoals.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState == SyncState.Deleted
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
            var unsynced = _context.FinancialGoals.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState != SyncState.Synchronized
                && (c.AccountId == 0 || c.ServerAccountId != 0)).ToList();

            foreach (var financialGoal in unsynced)
            {
                try
                {
                    switch (financialGoal.SyncState)
                    {
                        case SyncState.Created:

                            await PushCreatedAsync(financialGoal);
                            break;

                        case SyncState.Updated:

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
                ServerFamilyMemberId = financialGoal.ServerFamilyMemberId,
                ServerAccountId = financialGoal.ServerAccountId.Value,
                Name = financialGoal.Name,
                DateOfStart = financialGoal.DateOfStart,
                DateOfEnd = financialGoal.DateOfEnd,
                Sum = financialGoal.Sum,
                Status = financialGoal.Status,
                Description = financialGoal.Description,
                CreatedAt = financialGoal.CreatedAt,
                UpdatedAt = financialGoal.UpdatedAt
            };
            var createResponse = await _client.PostAsJsonAsync("api/financialGoal", createFinancialGoal);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverFinancialGoal = await createResponse.Content.ReadFromJsonAsync<FinancialGoalDTO>();
                if (serverFinancialGoal != null)
                {
                    financialGoal.ServerId = serverFinancialGoal.ServerId;
                    financialGoal.SyncState = SyncState.Synchronized;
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
                ServerFamilyMemberId = financialGoal.ServerFamilyMemberId,
                ServerAccountId = financialGoal.ServerAccountId.Value,
                Name = financialGoal.Name,
                DateOfStart = financialGoal.DateOfStart,
                DateOfEnd = financialGoal.DateOfEnd,
                Sum = financialGoal.Sum,
                Status = financialGoal.Status,
                Description = financialGoal.Description,
                CreatedAt = financialGoal.CreatedAt,
                UpdatedAt = financialGoal.UpdatedAt
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/financialGoal/{financialGoal.ServerId}",
                updateFinancialGoal);
            if (updateResponse.IsSuccessStatusCode)
            {
                financialGoal.SyncState = SyncState.Synchronized;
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
