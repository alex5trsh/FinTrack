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
            var response = await _client.GetAsync($"api/financialGoal/{Session.CurrentServerFamilyId}" +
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
                var local = await _context.FinancialGoals.FirstOrDefaultAsync(a => a.ServerId == id
                    && a.FamilyMember.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    _context.FinancialGoals.Remove(local);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullCreatedFinancialGoalsAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> accountMap,
            List<FinancialGoalDTO> financialGoals)
        {
            if (financialGoals.Count == 0)
                return;

            foreach (var server in financialGoals)
            {
                var local = await _context.FinancialGoals.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.FamilyMember.FamilyId == Session.CurrentFamilyId && c.SyncState != SyncState.Deleted);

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
                    familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);
                    accountMap.TryGetValue(server.ServerAccountId, out var accountId);

                    var newFinancialGoal = new FinancialGoal(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId,
                        accountId, server.ServerAccountId, server.Name, server.DateOfStart, server.DateOfEnd, server.Sum,
                        server.Status, server.Description, SyncState.Synchronized, server.CreatedAt, server.UpdatedAt);

                    _context.FinancialGoals.Add(newFinancialGoal);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullInitialFinancialGoalsAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> accountMap)
        {
            var response = await _client.GetAsync($"api/financialGoal/{Session.CurrentServerFamilyId}/initial");

            if (!response.IsSuccessStatusCode)
                return;

            var financialGoals = await response.Content.ReadFromJsonAsync<List<FinancialGoalDTO>>();

            if (financialGoals.Count == 0)
                return;

            foreach (var server in financialGoals)
            {
                familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);
                accountMap.TryGetValue(server.ServerAccountId, out var accountId);

                var local = new FinancialGoal(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId,
                        accountId, server.ServerAccountId, server.Name, server.DateOfStart, server.DateOfEnd, server.Sum,
                        server.Status, server.Description, SyncState.Synchronized, server.CreatedAt, server.UpdatedAt);

                _context.FinancialGoals.Add(local);
            }

            await _context.SaveChangesAsync();
        }
    }
}
