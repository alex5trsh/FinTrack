using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Category;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    public class CategoryPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public CategoryPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task<CategoryPullDTO> GetCategoriesAsync()
        {
            var response = await _client.GetAsync($"api/category/{Session.CurrentServerUserId}" +
                $"?lastSync={Session.LastSync:o}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<CategoryPullDTO>();
        }

        public async Task PullDeletedCategoriesAsync(List<int> categoryIds)
        {
            if (categoryIds.Count == 0)
                return;

            foreach (var id in categoryIds)
            {
                var local = await _context.Categories
                    .FirstOrDefaultAsync(a => a.ServerId == id
                    && a.UserId == Session.CurrentUserId);

                if (local != null)
                {
                    _context.Categories.Remove(local);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<Dictionary<int, int>> PullCreatedCategoriesAsync(List<CategoryDTO> categories)
        {
            if (categories.Count == 0)
                return null;

            foreach (var server in categories)
            {
                var local = await _context.Categories.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.UserId == Session.CurrentUserId && c.SyncState != SyncState.Deleted);

                if (local != null)
                {
                    if (local.SyncState == SyncState.Synchronized || server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateCategory(null, server.ServerParentCategoryId, server.Name, server.Type,
                            server.UpdatedAt);
                    }
                }
                else
                {
                    var newCategory = new Category(server.ServerId, Session.CurrentUserId, server.ServerUserId, null,
                    server.ServerParentCategoryId, server.Name, server.Type, SyncState.Synchronized, server.CreatedAt,
                    server.UpdatedAt);
                    _context.Categories.Add(newCategory);
                }
            }

            await _context.SaveChangesAsync();

            var categoryMap = await _context.Categories.Where(c => c.UserId == Session.CurrentUserId 
                && c.ServerId != null
                && c.SyncState != SyncState.Deleted)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);

            var locals = await _context.Categories
                .Where(c => c.ServerParentCategoryId != null
                && c.SyncState != SyncState.Deleted)
                .ToListAsync();

            foreach (var category in locals)
            {
                category.ParentCategoryId = categoryMap[category.ServerParentCategoryId.Value];
            }

            await _context.SaveChangesAsync();

            return categoryMap;
        }

        public async Task<Dictionary<int, int>> PullInitialCategoriesAsync()
        {
            var response = await _client.GetAsync($"api/category/{Session.CurrentServerUserId}/initial");

            if (!response.IsSuccessStatusCode)
                return null;

            var categories = await response.Content.ReadFromJsonAsync<List<CategoryDTO>>();

            if (categories.Count == 0)
                return null;

            foreach (var server in categories)
            {
                var local = new Category(server.ServerId,Session.CurrentUserId, server.ServerUserId, null,
                    server.ServerParentCategoryId,server.Name, server.Type, SyncState.Synchronized, server.CreatedAt,
                    server.UpdatedAt);

                _context.Categories.Add(local);
            }

            await _context.SaveChangesAsync();

            var categoryMap = await _context.Categories.Where(c => c.UserId == Session.CurrentUserId 
                && c.ServerId != null
                && c.SyncState != SyncState.Deleted)
                .ToDictionaryAsync(c => c.ServerId.Value, c => c.Id);

            var locals = await _context.Categories
                .Where(c => c.ServerParentCategoryId != null
                && c.SyncState != SyncState.Deleted)
                .ToListAsync();

            foreach (var category in locals)
            {
                category.ParentCategoryId = categoryMap[category.ServerParentCategoryId.Value];
            }

            await _context.SaveChangesAsync();

            return categoryMap;
        }
    }
}
