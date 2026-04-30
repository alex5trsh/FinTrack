using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Budget;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    public class BudgetPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public BudgetPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }
        
        public async Task<BudgetPullDTO> GetBudgetsAsync()
        {
            var response = await _client.GetAsync($"api/budget/{Session.CurrentServerFamilyId}" +
                $"?lastSync={Session.LastSync:o}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<BudgetPullDTO>();
        }
        
        public async Task PullDeletedBudgetsAsync(List<int> budgetIds)
        {
            if (budgetIds.Count == 0)
                return;

            foreach (var id in budgetIds)
            {
                var local = await _context.Budgets
                    .FirstOrDefaultAsync(a => a.ServerId == id
                    && a.FamilyMember.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    _context.Budgets.Remove(local);
                }
            }

            await _context.SaveChangesAsync();

        }
        
        public async Task PullCreatedBudgetsAsync(Dictionary<int, int> familyMemberMap, 
            Dictionary<int, int> categoryMap, Dictionary<int, int> accountMap,
            List<BudgetDTO> budgets)
        {
            if (budgets.Count == 0)
                return;

            foreach (var server in budgets)
            {
                int? categoryId = null;
                int? accountId = null;
                if (server.ServerCategoryId != null)
                {
                    categoryMap.TryGetValue(server.ServerCategoryId.Value, out var mappedCategoryId);
                    categoryId = mappedCategoryId;
                }
                if (server.ServerAccountId != null)
                {
                    accountMap.TryGetValue(server.ServerAccountId.Value, out var mappedAccountId);
                    accountId = mappedAccountId;
                }
                var local = await _context.Budgets.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.FamilyMemberId == Session.CurrentFamilyMemberId && c.SyncState != SyncState.Deleted);

                if (local != null)
                {
                    if (local.SyncState == SyncState.Synchronized || server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateBudget(categoryId,server.ServerCategoryId, accountId, server.ServerAccountId, 
                            server.StartOfPeriod, server.EndOfPeriod,server.LimitAmount, server.UpdatedAt);
                    }
                }
                else
                {
                    familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                    var newBudget = new Budget(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId, categoryId,
                    server.ServerCategoryId, accountId, server.ServerAccountId, server.StartOfPeriod, server.EndOfPeriod,
                    server.LimitAmount, SyncState.Synchronized, server.CreatedAt, server.UpdatedAt);

                    _context.Budgets.Add(newBudget);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullInitialBudgetsAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> categoryMap, 
            Dictionary<int, int> accountMap)
        {
            var response = await _client.GetAsync($"api/budget/{Session.CurrentServerFamilyId}/initial");

            if (!response.IsSuccessStatusCode)
                return;

            var budgets = await response.Content.ReadFromJsonAsync<List<BudgetDTO>>();

            if (budgets.Count == 0)
                return;

            foreach (var server in budgets)
            {
                int? categoryId = null;
                int? accountId = null;
                if (server.ServerCategoryId != null)
                {
                    categoryMap.TryGetValue(server.ServerCategoryId.Value, out var mappedCategoryId);
                    categoryId = mappedCategoryId;
                }
                if (server.ServerAccountId != null)
                {
                    accountMap.TryGetValue(server.ServerAccountId.Value, out var mappedAccountId);
                    accountId = mappedAccountId;
                }
                familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                var local = new Budget(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId, categoryId,
                    server.ServerCategoryId, accountId, server.ServerAccountId, server.StartOfPeriod,server.EndOfPeriod,
                    server.LimitAmount, SyncState.Synchronized, server.CreatedAt,server.UpdatedAt);

                _context.Budgets.Add(local);
            }

            await _context.SaveChangesAsync();
        }
    }
}
