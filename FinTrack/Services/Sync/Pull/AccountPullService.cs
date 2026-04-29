using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Account;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    public class AccountPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public AccountPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }
        
        public async Task<AccountPullDTO> GetAccountsAsync()
        {
            var response = await _client.GetAsync($"api/account/{Session.CurrentServerFamilyId}" +
                $"?lastSync={Session.LastSync:o}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<AccountPullDTO>();            
        }
        
        public async Task PullDeletedAccountsAsync(List<int> accountIds)
        {
            if (accountIds.Count == 0)
                return;

            foreach (var id in accountIds)
            {
                var local = await _context.Accounts.FirstOrDefaultAsync(a => a.ServerId == id 
                    && a.FamilyMember.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    _context.Accounts.Remove(local);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task<Dictionary<int, int>> PullCreatedAccountsAsync(Dictionary<int, int> familyMemberMap,
            List<AccountDTO> accounts)
        {
            if (accounts.Count == 0)
                return await _context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId
                && c.ServerId != null
                && c.SyncState != SyncState.Deleted)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);

            foreach (var server in accounts)
            {
                var local = await _context.Accounts.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.FamilyMember.FamilyId == Session.CurrentFamilyId && c.SyncState != SyncState.Deleted);

                if (local != null)
                {
                    if (local.SyncState == SyncState.Synchronized || server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateAccount(server.Name, server.Type, server.CurrentBalance, server.IsActive,
                            server.UpdatedAt);
                    }
                }
                else
                {
                    familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                    var newAccount = new Account(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId,
                        server.Name, server.Type, server.CurrentBalance, server.IsActive, SyncState.Synchronized,
                        server.CreatedAt, server.UpdatedAt);

                    _context.Accounts.Add(newAccount);
                }
            }

            await _context.SaveChangesAsync();

            return await _context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId 
                && c.ServerId != null
                && c.SyncState != SyncState.Deleted)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);
        }
        
        public async Task<Dictionary<int, int>> PullInitialAccountsAsync(Dictionary<int, int> familyMemberMap)
        {
            var response = await _client.GetAsync($"api/account/{Session.CurrentServerFamilyId}/initial");

            if (!response.IsSuccessStatusCode)
                return null;

            var accounts = await response.Content.ReadFromJsonAsync<List<AccountDTO>>();

            if (accounts.Count == 0)
                return null;

            foreach (var server in accounts)
            {
                familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                var local = new Account(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId, server.Name, 
                    server.Type, server.CurrentBalance, server.IsActive, SyncState.Synchronized, server.CreatedAt,
                    server.UpdatedAt);

                _context.Accounts.Add(local);
            }

            await _context.SaveChangesAsync();

            return await _context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId 
                && c.ServerId != null
                && c.SyncState != SyncState.Deleted)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);
        }
    }
}
