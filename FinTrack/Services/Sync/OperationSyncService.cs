using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync
{
    public class OperationSyncService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public OperationSyncService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task SyncDeletedOperationsAsync()
        {
            var unsynced = _context.Operations.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState == SyncState.Удалено
                && ((c.CategoryId == null) == (c.ServerCategoryId == null))
                && ((c.AccountFromId == null) == (c.ServerAccountFromId == null))
                && ((c.AccountToId == null) == (c.ServerAccountToId == null)))
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Id)
                .ToList();

            foreach (var operation in unsynced)
            {
                try
                {
                    await SyncDeletedAsync(operation);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();

            }
        }

        public async Task SyncCreatedOperationsAsync()
        {
            var unsynced = _context.Operations.Where(c => c.UserId == Session.CurrentUserId
                && c.SyncState != SyncState.Синхронизировано
                && ((c.CategoryId == null) == (c.ServerCategoryId == null))
                && ((c.AccountFromId == null) == (c.ServerAccountFromId == null))
                && ((c.AccountToId == null) == (c.ServerAccountToId == null)))
                .OrderBy (c => c.Date)
                .ThenBy (c => c.Id)
                .ToList();

            foreach (var operation in unsynced)
            {
                try
                {
                    switch (operation.SyncState)
                    {
                        case SyncState.Добавлено:

                            await SyncCreatedAsync(operation);
                            break;

                        case SyncState.Обновлено:

                            await SyncUpdatedAsync(operation);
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

        private async Task SyncCreatedAsync(Operation operation)
        {
            var createOperation = new OperationDTO
            {
                ServerId = operation.ServerId,
                ServerUserId = operation.ServerUserId,
                Date = operation.Date,
                Type = operation.Type,
                ServerCategoryId = operation.ServerCategoryId,
                Sum = operation.Sum,
                ServerAccountFromId = operation.ServerAccountFromId,
                ServerAccountToId = operation.ServerAccountToId,
                Description = operation.Description
            };
            var createResponse = await _client.PostAsJsonAsync("api/operation", createOperation);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverOperation = await createResponse.Content.ReadFromJsonAsync<OperationDTO>();
                if (serverOperation != null)
                {
                    operation.ServerId = serverOperation.ServerId;
                    operation.SyncState = SyncState.Синхронизировано;
                }
            }
        }

        private async Task SyncUpdatedAsync(Operation operation)
        {
            var updateOperation = new OperationDTO
            {
                ServerId = operation.ServerId,
                ServerUserId = operation.ServerUserId,
                Date = operation.Date,
                Type = operation.Type,
                ServerCategoryId = operation.ServerCategoryId,
                Sum = operation.Sum,
                ServerAccountFromId = operation.ServerAccountFromId,
                ServerAccountToId = operation.ServerAccountToId,
                Description = operation.Description
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/operation/{operation.ServerId}",
                updateOperation);
            if (updateResponse.IsSuccessStatusCode)
            {
                operation.SyncState = SyncState.Синхронизировано;
            }
        }

        private async Task SyncDeletedAsync(Operation operation)
        {
            var deleteResponse = await _client.DeleteAsync($"api/operation/{operation.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.Operations.Remove(operation);
            }
        }
    }
}
