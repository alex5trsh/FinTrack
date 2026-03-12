using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync
{
    public class ReminderSyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public ReminderSyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task SyncDeletedRemindersAsync()
        {
            var unsynced = _context.Reminders.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState == SyncState.Удалено
                && ((c.CategoryId == null) == (c.ServerCategoryId == null))
                && ((c.AccountId == null) == (c.ServerAccountId == null))).ToList();

            foreach (var reminder in unsynced)
            {
                try
                {
                    await SyncDeletedAsync(reminder);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();

            }
        }

        public async Task SyncCreatedRemindersAsync()
        {
            var unsynced = _context.Reminders.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState != SyncState.Синхронизировано
                && ((c.CategoryId == null) == (c.ServerCategoryId == null))
                && ((c.AccountId == null) == (c.ServerAccountId == null))).ToList();

            foreach (var reminder in unsynced)
            {
                try
                {
                    switch (reminder.SyncState)
                    {
                        case SyncState.Добавлено:

                            await SyncCreatedAsync(reminder);
                            break;

                        case SyncState.Обновлено:

                            await SyncUpdatedAsync(reminder);
                            break;

                        case SyncState.Удалено:

                            await SyncDeletedAsync(reminder);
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

        private async Task SyncCreatedAsync(Reminder reminder)
        {
            var createReminder = new ReminderDTO
            {
                ServerId = reminder.ServerId,
                ServerUserId = reminder.ServerUserId,
                ServerAccountId = reminder.ServerAccountId,
                ServerCategoryId = reminder.ServerCategoryId,
                Type = reminder.Type,
                Text = reminder.Text,
                Date = reminder.Date,
                Time = reminder.Time,
                IsComplete = reminder.IsComplete
            };
            var createResponse = await _client.PostAsJsonAsync("api/reminder", createReminder);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverReminder = await createResponse.Content.ReadFromJsonAsync<CategoryDTO>();
                if (serverReminder != null)
                {
                    reminder.ServerId = serverReminder.ServerId;
                    reminder.SyncState = SyncState.Синхронизировано;
                }
            }
        }

        private async Task SyncUpdatedAsync(Reminder reminder)
        {
            var updateReminder = new ReminderDTO
            {
                ServerId = reminder.ServerId,
                ServerUserId = reminder.ServerUserId,
                ServerAccountId = reminder.ServerAccountId,
                ServerCategoryId = reminder.ServerCategoryId,
                Type = reminder.Type,
                Text = reminder.Text,
                Date = reminder.Date,
                Time = reminder.Time,
                IsComplete = reminder.IsComplete
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/reminder/{reminder.ServerId}",
                updateReminder);
            if (updateResponse.IsSuccessStatusCode)
            {
                reminder.SyncState = SyncState.Синхронизировано;
            }
        }

        private async Task SyncDeletedAsync(Reminder reminder)
        {
            var deleteResponse = await _client.DeleteAsync($"api/reminder/{reminder.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.Reminders.Remove(reminder);
            }
        }
    }
}
