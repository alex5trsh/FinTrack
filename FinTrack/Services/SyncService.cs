using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public class SyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public SyncService(FinTrackContext context)
        {
            _context = context;
            _client = new HttpClient();
        }

        public async Task SyncCategoriesAsync()
        {
            var unsynced = _context.Categories.Where(c => c.UserId == Session.CurrentUserId 
                && c.SyncState != SyncState.Синхронизировано).ToList();

            foreach (var category in unsynced)
            {
                try
                {
                    switch (category.SyncState)
                    {
                        case SyncState.Добавлено:

                            var categoryDTO = new CategoryDTO { 
                                ServerId = category.ServerId, 
                                ServerUserId = category.ServerUserId,
                                ServerParentCategoryId = category.ServerParentCategoryId,
                                Name = category.Name,
                                Type = category.Type};
                            var createResponse = await _client.PostAsJsonAsync("http://localhost:5223/api/category", categoryDTO);
                            if (createResponse.IsSuccessStatusCode)
                            {
                                var serverCategory = await createResponse.Content.ReadFromJsonAsync<CategoryDTO>();
                                if(serverCategory != null)
                                {
                                    category.ServerId = serverCategory.ServerId;
                                    category.ServerParentCategoryId = serverCategory.ServerParentCategoryId;
                                    category.SyncState = SyncState.Обновлено;
                                }                                
                            }
                            break;

                        case SyncState.Обновлено:
                            // await _client.PutAsJsonAsync("http://localhost:5223/categories", category);
                            //if (createResponse.IsSuccessStatusCode)
                            //{
                            //    var serverCategory = await createResponse.Content.ReadAsStringAsync<Category>();
                            //    category.SyncState = SyncState.Обновлено;
                            //}
                            break;

                        case SyncState.Удалено:
                            //await _client.DeleteAsync("http://localhost:5223/categories", category);
                            //_context.Categories.Remove(category);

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
    }
}
