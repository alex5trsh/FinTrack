using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.FinancialGoal;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    internal class FinancialGoalPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public FinancialGoalPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task<FinancialGoalPullDTO> GetFinancialGoalsAsync()
        {
            var response = await _client.GetAsync($"api/financialGoal/{Session.CurrentServerUserId}" +
                $"?lastSync={Session.LastSync:o}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FinancialGoalPullDTO>();
        }

        public async Task PullDeletedFinancialGoalsAsync(List<int> financialGoalIds)
        {
            if (financialGoalIds.Count == 0)
                return;

            foreach (var id in financialGoalIds)
            {
                var local = await _context.FinancialGoals
                    .FirstOrDefaultAsync(a => a.ServerId == id
                    && a.UserId == Session.CurrentUserId);

                if (local != null)
                {
                    _context.FinancialGoals.Remove(local);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task PullCreatedFinancialGoalsAsync(Dictionary<int, int> accountMap,
            List<FinancialGoalDTO> financialGoals)
        {
            if (financialGoals.Count == 0)
                return;

            foreach (var server in financialGoals)
            {
                var local = await _context.FinancialGoals.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.UserId == Session.CurrentUserId && c.SyncState != SyncState.Deleted);

                if (local != null)
                {
                    if (local.SyncState == SyncState.Synchronized || server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateFinancialGoal(server.Name,server.DateOfStart,server.DateOfEnd,server.Sum,
                            server.Status,server.Description, server.UpdatedAt);
                    }
                }
                else
                {
                    accountMap.TryGetValue(server.ServerAccountId, out var accountId);

                    var newFinancialGoal = new FinancialGoal(server.ServerId, Session.CurrentUserId, server.ServerUserId,
                        accountId, server.ServerAccountId, server.Name, server.DateOfStart, server.DateOfEnd, server.Sum,
                        server.Status, server.Description, SyncState.Synchronized, server.CreatedAt, server.UpdatedAt);

                    _context.FinancialGoals.Add(newFinancialGoal);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task PullInitialFinancialGoalsAsync(Dictionary<int, int> accountMap)
        {
            var response = await _client.GetAsync($"api/financialGoal/{Session.CurrentServerUserId}/initial");

            if (!response.IsSuccessStatusCode)
                return;

            var financialGoals = await response.Content.ReadFromJsonAsync<List<FinancialGoalDTO>>();

            if (financialGoals.Count == 0)
                return;

            foreach (var server in financialGoals)
            {
                accountMap.TryGetValue(server.ServerAccountId, out var accountId);

                var local = new FinancialGoal(server.ServerId, Session.CurrentUserId, server.ServerUserId,
                        accountId, server.ServerAccountId, server.Name, server.DateOfStart, server.DateOfEnd, server.Sum,
                        server.Status, server.Description, SyncState.Synchronized, server.CreatedAt, server.UpdatedAt);

                _context.FinancialGoals.Add(local);
            }

            await _context.SaveChangesAsync();
        }
    }
}
