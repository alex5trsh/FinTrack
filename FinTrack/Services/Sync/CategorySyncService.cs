using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync
{
    public class CategorySyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public CategorySyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task SyncDeletedCategoriesAsync()
        {
            var unsynced = _context.Categories.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState == SyncState.Удалено
                && ((c.ParentCategoryId == null) == (c.ServerParentCategoryId == null))).ToList();

            foreach (var category in unsynced)
            {
                try
                {

                    await SyncDeletedAsync(category);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();

            }
        }

        public async Task SyncCreatedCategoriesAsync()
        {
            var unsynced = _context.Categories.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState != SyncState.Синхронизировано
                && ((c.ParentCategoryId == null) == (c.ServerParentCategoryId == null))).ToList();

            foreach (var category in unsynced)
            {
                try
                {
                    switch (category.SyncState)
                    {
                        case SyncState.Добавлено:

                            await SyncCreatedAsync(category);
                            break;

                        case SyncState.Обновлено:

                            await SyncUpdatedAsync(category);
                            break;

                        case SyncState.Удалено:
                           
                            await SyncDeletedAsync(category);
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

        private async Task SyncCreatedAsync(Category category)
        {
            var createCategory = new CategoryDTO
            {
                ServerId = category.ServerId,
                ServerUserId = category.ServerUserId,
                ServerParentCategoryId = category.ServerParentCategoryId,
                Name = category.Name,
                Type = category.Type
            };
            var createResponse = await _client.PostAsJsonAsync("api/category", createCategory);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverCategory = await createResponse.Content.ReadFromJsonAsync<CategoryDTO>();
                if (serverCategory != null)
                {
                    category.ServerId = serverCategory.ServerId;
                    category.ServerParentCategoryId = serverCategory.ServerParentCategoryId;
                    category.SyncState = SyncState.Синхронизировано;

                    var budgets = _context.Budgets.Where(b => b.CategoryId == category.Id 
                        && b.UserId == Session.CurrentUserId);
                    foreach (var budget in budgets)
                        budget.ServerCategoryId = category.ServerId;

                    var reminders = _context.Reminders.Where(r => r.CategoryId == category.Id 
                        && r.UserId == Session.CurrentUserId);
                    foreach (var reminder in reminders)
                        reminder.ServerCategoryId = category.ServerId;

                    var subCategories = _context.Categories.Where(r => r.ParentCategoryId == category.Id
                        && r.UserId == Session.CurrentUserId);
                    foreach (var sub in subCategories)
                        sub.ServerParentCategoryId = category.ServerId;
                }
            }
        }

        private async Task SyncUpdatedAsync(Category category)
        {
            var updateCategory = new CategoryDTO
            {
                ServerId = category.ServerId,
                ServerUserId = category.ServerUserId,
                ServerParentCategoryId = category.ServerParentCategoryId,
                Name = category.Name,
                Type = category.Type
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/category/{category.ServerId}",
                updateCategory);
            if (updateResponse.IsSuccessStatusCode)
            {
                category.SyncState = SyncState.Синхронизировано;
            }
        }

        private async Task SyncDeletedAsync(Category category)
        {
            var deleteResponse = await _client.DeleteAsync($"api/category/{category.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                var budgets = _context.Budgets
                    .Where(b => b.CategoryId == category.Id && b.UserId == Session.CurrentUserId)
                    .ToList();

                var reminders = _context.Reminders
                    .Where(r => r.CategoryId == category.Id && r.UserId == Session.CurrentUserId)
                    .ToList();

                var subCategories = _context.Categories
                    .Where(r => r.ParentCategoryId == category.Id && r.UserId == Session.CurrentUserId)
                    .ToList();

                _context.Budgets.RemoveRange(budgets);
                _context.Reminders.RemoveRange(reminders);
                _context.Categories.RemoveRange(subCategories);
                _context.Categories.Remove(category);
            }
        }
    }
}
