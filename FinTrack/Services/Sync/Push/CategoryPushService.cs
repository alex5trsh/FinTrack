using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Category;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class CategoryPushService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public CategoryPushService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task PushDeletedCategoriesAsync()
        {
            var unsynced = _context.Categories.Where(c => c.FamilyId == Session.CurrentFamilyId
                && c.SyncState == SyncState.Deleted
                && c.ParentCategoryId == null == (c.ServerParentCategoryId == null)).ToList();

            foreach (var category in unsynced)
            {
                try
                {

                    await PushDeletedAsync(category);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();

            }
        }

        public async Task PushCreatedCategoriesAsync()
        {
            var unsynced = _context.Categories.Where(c => c.FamilyId == Session.CurrentFamilyId
                && c.SyncState != SyncState.Synchronized
                && c.ParentCategoryId == null == (c.ServerParentCategoryId == null)).ToList();

            foreach (var category in unsynced)
            {
                try
                {
                    switch (category.SyncState)
                    {
                        case SyncState.Created:

                            await PushCreatedAsync(category);
                            break;

                        case SyncState.Updated:

                            await PushUpdatedAsync(category);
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

        private async Task PushCreatedAsync(Category category)
        {
            var createCategory = new CategoryDTO
            {
                ServerId = category.ServerId,
                ServerFamilyId = category.ServerFamilyId,
                ServerParentCategoryId = category.ServerParentCategoryId,
                Name = category.Name,
                Type = category.Type,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
            var createResponse = await _client.PostAsJsonAsync("api/category", createCategory);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverCategory = await createResponse.Content.ReadFromJsonAsync<CategoryDTO>();
                if (serverCategory != null)
                {
                    category.ServerId = serverCategory.ServerId;
                    category.ServerParentCategoryId = serverCategory.ServerParentCategoryId;
                    category.SyncState = SyncState.Synchronized;

                    var budgets = _context.Budgets.Where(b => b.CategoryId == category.Id 
                        && b.FamilyMember.FamilyId == Session.CurrentFamilyId);
                    foreach (var budget in budgets)
                        budget.ServerCategoryId = category.ServerId;

                    var reminders = _context.Reminders.Where(r => r.CategoryId == category.Id 
                        && r.FamilyMember.FamilyId == Session.CurrentFamilyId);
                    foreach (var reminder in reminders)
                        reminder.ServerCategoryId = category.ServerId;

                    var subCategories = _context.Categories.Where(r => r.ParentCategoryId == category.Id
                        && r.FamilyId == Session.CurrentFamilyId);
                    foreach (var sub in subCategories)
                        sub.ServerParentCategoryId = category.ServerId;
                }
            }
        }

        private async Task PushUpdatedAsync(Category category)
        {
            var updateCategory = new CategoryDTO
            {
                ServerId = category.ServerId,
                ServerFamilyId = category.ServerFamilyId,
                ServerParentCategoryId = category.ServerParentCategoryId,
                Name = category.Name,
                Type = category.Type,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/category/{category.ServerId}",
                updateCategory);
            if (updateResponse.IsSuccessStatusCode)
            {
                category.SyncState = SyncState.Synchronized;
            }
        }

        private async Task PushDeletedAsync(Category category)
        {
            var deleteResponse = await _client.DeleteAsync($"api/category/{category.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                var budgets = _context.Budgets
                    .Where(b => b.CategoryId == category.Id && b.FamilyMember.FamilyId == Session.CurrentFamilyId)
                    .ToList();

                var reminders = _context.Reminders
                    .Where(r => r.CategoryId == category.Id && r.FamilyMember.FamilyId == Session.CurrentFamilyId)
                    .ToList();

                var subCategories = _context.Categories
                    .Where(r => r.ParentCategoryId == category.Id && r.FamilyId == Session.CurrentFamilyId)
                    .ToList();

                _context.Budgets.RemoveRange(budgets);
                _context.Reminders.RemoveRange(reminders);
                _context.Categories.RemoveRange(subCategories);
                _context.Categories.Remove(category);
            }
        }
    }
}
