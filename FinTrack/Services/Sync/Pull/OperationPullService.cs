using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Operation;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    internal class OperationPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public OperationPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }
        
        public async Task<OperationPullDTO> GetOperationsAsync()
        {
            var response = await _client.GetAsync($"api/operation/{Session.CurrentServerFamilyId}" +
                $"?lastSync={Session.LastSync:o}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<OperationPullDTO>();
        }
        
        public async Task PullDeletedOperationsAsync(List<int> operationIds)
        {
            if (operationIds.Count == 0)
                return;

            foreach (var id in operationIds)
            {
                var local = await _context.Operations.FirstOrDefaultAsync(a => a.ServerId == id
                    && a.FamilyMember.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    _context.Operations.Remove(local);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullCreatedOperationsAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> categoryMap, 
            Dictionary<int, int> accountMap, List<OperationDTO> operations)
        {
            if (operations.Count == 0)
                return;

            foreach (var server in operations)
            {
                int? categoryId = null;
                int? accountFromId = null;
                int? accountToId = null;
                if (server.ServerCategoryId != null)
                {
                    categoryMap.TryGetValue(server.ServerCategoryId.Value, out var mappedCategoryId);
                    categoryId = mappedCategoryId;
                }
                if (server.ServerAccountFromId != null)
                {
                    accountMap.TryGetValue(server.ServerAccountFromId.Value, out var mappedAccountId);
                    accountFromId = mappedAccountId;
                }
                if (server.ServerAccountToId != null)
                {
                    accountMap.TryGetValue(server.ServerAccountToId.Value, out var mappedAccountId);
                    accountToId = mappedAccountId;
                }
               
                var local = await _context.Operations.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.FamilyMember.FamilyId == Session.CurrentFamilyId && c.SyncState != SyncState.Deleted);

                if (local != null)
                {
                    if (local.SyncState == SyncState.Synchronized || server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateOperation(server.Date, server.Type, categoryId, server.ServerCategoryId, 
                            server.Sum, accountFromId, server.ServerAccountFromId, accountToId, 
                            server.ServerAccountToId, server.Description, server.UpdatedAt);
                    }
                }
                else
                {
                    familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                    var newOperation = new Operation(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId,
                        server.Date,server.Type, categoryId, server.ServerCategoryId, server.Sum, accountFromId, 
                        server.ServerAccountFromId,accountToId, server.ServerAccountToId, server.Description, SyncState.Synchronized,
                        server.CreatedAt, server.UpdatedAt);
                    _context.Operations.Add(newOperation);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullInitialOperationsAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> categoryMap,
            Dictionary<int, int> accountMap)
        {
            var response = await _client.GetAsync($"api/operation/{Session.CurrentServerFamilyId}/initial");

            if (!response.IsSuccessStatusCode)
                return;

            var operations = await response.Content.ReadFromJsonAsync<List<OperationDTO>>();

            if (operations.Count == 0)
                return;

            foreach (var server in operations)
            {
                int? categoryId = null;
                int? accountFromId = null;
                int? accountToId = null;
                if (server.ServerCategoryId != null)
                {
                    categoryMap.TryGetValue(server.ServerCategoryId.Value, out var mappedCategoryId);
                    categoryId = mappedCategoryId;
                }
                if (server.ServerAccountFromId != null)
                {
                    accountMap.TryGetValue(server.ServerAccountFromId.Value, out var mappedAccountId);
                    accountFromId = mappedAccountId;
                }
                if (server.ServerAccountToId != null)
                {
                    accountMap.TryGetValue(server.ServerAccountToId.Value, out var mappedAccountId);
                    accountToId = mappedAccountId;
                }
                familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                var local = new Operation(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId, server.Date,
                    server.Type, categoryId, server.ServerCategoryId, server.Sum, accountFromId, server.ServerAccountFromId,
                    accountToId, server.ServerAccountToId, server.Description, SyncState.Synchronized,
                    server.CreatedAt, server.UpdatedAt);

                _context.Operations.Add(local);
            }

            await _context.SaveChangesAsync();
        }
    }
}
