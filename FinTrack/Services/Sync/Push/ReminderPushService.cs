using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using FinTrackLibrary.DTO.Category;
using FinTrackLibrary.DTO.Reminder;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class ReminderPushService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public ReminderPushService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task PushDeletedRemindersAsync()
        {
            var unsynced = _context.Reminders.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId      
                && c.SyncState == SyncState.Deleted
                && c.CategoryId == null == (c.ServerCategoryId == null)
                && c.AccountId == null == (c.ServerAccountId == null)).ToList();

            foreach (var reminder in unsynced)
            {
                try
                {
                    await PushDeletedAsync(reminder);
                }
                catch
                {
                    return;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task PushCreatedRemindersAsync()
        {
            var unsynced = _context.Reminders.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState != SyncState.Synchronized
                && c.CategoryId == null == (c.ServerCategoryId == null)
                && c.AccountId == null == (c.ServerAccountId == null)).ToList();

            foreach (var reminder in unsynced)
            {
                try
                {
                    switch (reminder.SyncState)
                    {
                        case SyncState.Created:

                            await PushCreatedAsync(reminder);
                            break;

                        case SyncState.Updated:

                            await PushUpdatedAsync(reminder);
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

        private async Task PushCreatedAsync(Reminder reminder)
        {
            var createReminder = new ReminderDTO
            {
                ServerId = reminder.ServerId,
                ServerFamilyMemberId = reminder.ServerFamilyMemberId,
                ServerAccountId = reminder.ServerAccountId,
                ServerCategoryId = reminder.ServerCategoryId,
                Type = reminder.Type,
                Text = reminder.Text,
                Date = reminder.Date,
                Time = reminder.Time,
                IsComplete = reminder.IsComplete,
                CreatedAt = reminder.CreatedAt,
                UpdatedAt = reminder.UpdatedAt
            };
            var createResponse = await _client.PostAsJsonAsync("api/reminder", createReminder);
            if (!createResponse.IsSuccessStatusCode)
                return;

            var serverReminder = await createResponse.Content.ReadFromJsonAsync<CategoryDTO>();
            if (serverReminder == null)
                return;

            reminder.SyncReminder(serverReminder.ServerId, serverReminder.UpdatedAt);
        }

        private async Task PushUpdatedAsync(Reminder reminder)
        {
            var updateReminder = new ReminderDTO
            {
                ServerId = reminder.ServerId,
                ServerFamilyMemberId = reminder.ServerFamilyMemberId,
                ServerAccountId = reminder.ServerAccountId,
                ServerCategoryId = reminder.ServerCategoryId,
                Type = reminder.Type,
                Text = reminder.Text,
                Date = reminder.Date,
                Time = reminder.Time,
                IsComplete = reminder.IsComplete,
                CreatedAt = reminder.CreatedAt,
                UpdatedAt = reminder.UpdatedAt
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/reminder",updateReminder);
            if (!updateResponse.IsSuccessStatusCode)
                return;

            var updatedAt = await updateResponse.Content.ReadFromJsonAsync<DateTime?>();

            if (updatedAt == null)
                return;
            reminder.SyncReminder(null, updatedAt.Value);
        }

        private async Task PushDeletedAsync(Reminder reminder)
        {
            var deleteResponse = await _client.DeleteAsync($"api/reminder/{reminder.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.Reminders.Remove(reminder);
            }
        }
    }
}
