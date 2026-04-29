using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Reminder;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    internal class ReminderPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public ReminderPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task<ReminderPullDTO> GetRemindersAsync()
        {
            var response = await _client.GetAsync($"api/reminder/{Session.CurrentServerFamilyId}" +
                $"?lastSync={Session.LastSync:o}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ReminderPullDTO>();
        }
        
        public async Task PullDeletedRemindersAsync(List<int> reminderIds)
        {
            if (reminderIds.Count == 0)
                return;

            foreach (var id in reminderIds)
            {
                var local = await _context.Reminders.FirstOrDefaultAsync(a => a.ServerId == id
                    && a.FamilyMember.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    _context.Reminders.Remove(local);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullCreatedRemindersAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> categoryMap, 
            Dictionary<int, int> accountMap, List<ReminderDTO> reminders)
        {
            if (reminders.Count == 0)
                return;

            foreach (var server in reminders)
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
                
                var local = await _context.Reminders.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                && c.FamilyMember.FamilyId == Session.CurrentFamilyId && c.SyncState != SyncState.Deleted);

                if (local != null)
                {
                    if (local.SyncState == SyncState.Synchronized || server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateReminder(accountId,server.ServerAccountId, categoryId, server.ServerCategoryId, 
                            server.Type, server.Text,server.Date, server.Time, server.IsComplete, server.UpdatedAt);
                    }
                }
                else
                {
                    familyMemberMap.TryGetValue(server.ServerFamilyMemberId, out var mappedFamilyMemberId);

                    var newReminder = new Reminder(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId,
                        accountId,server.ServerAccountId, categoryId, server.ServerCategoryId, server.Type, server.Text,
                        server.Date, server.Time, server.IsComplete, SyncState.Synchronized, server.CreatedAt,
                        server.UpdatedAt);
                    _context.Reminders.Add(newReminder);
                }
            }

            await _context.SaveChangesAsync();
        }
        
        public async Task PullInitialRemindersAsync(Dictionary<int, int> familyMemberMap, Dictionary<int, int> categoryMap,
            Dictionary<int, int> accountMap)
        {
            var response = await _client.GetAsync($"api/reminder/{Session.CurrentServerFamilyId}/initial");

            if (!response.IsSuccessStatusCode)
                return;

            var reminders = await response.Content.ReadFromJsonAsync<List<ReminderDTO>>();

            if (reminders.Count == 0)
                return;

            foreach (var server in reminders)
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

                var local = new Reminder(server.ServerId, mappedFamilyMemberId, server.ServerFamilyMemberId, accountId,
                    server.ServerAccountId, categoryId, server.ServerCategoryId, server.Type, server.Text,
                    server.Date, server.Time, server.IsComplete, SyncState.Synchronized, server.CreatedAt,
                    server.UpdatedAt);

                _context.Reminders.Add(local);
            }

            await _context.SaveChangesAsync();
        }
    }
}
