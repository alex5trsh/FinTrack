using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO.Operation;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class OperationPushService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public OperationPushService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task PushDeletedOperationsAsync()
        {
            var unsynced = _context.Operations.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState == SyncState.Deleted
                && c.CategoryId == null == (c.ServerCategoryId == null)
                && c.AccountFromId == null == (c.ServerAccountFromId == null)
                && c.AccountToId == null == (c.ServerAccountToId == null))
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Id)
                .ToList();

            foreach (var operation in unsynced)
            {
                try
                {
                    await PushDeletedAsync(operation);
                }
                catch
                {
                    return;
                }
                await _context.SaveChangesAsync();

            }
        }

        public async Task PushCreatedOperationsAsync()
        {
            var unsynced = _context.Operations.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.SyncState != SyncState.Synchronized
                && c.CategoryId == null == (c.ServerCategoryId == null)
                && c.AccountFromId == null == (c.ServerAccountFromId == null)
                && c.AccountToId == null == (c.ServerAccountToId == null))
                .OrderBy (c => c.Date)
                .ThenBy (c => c.Id)
                .ToList();

            foreach (var operation in unsynced)
            {
                try
                {
                    switch (operation.SyncState)
                    {
                        case SyncState.Created:

                            await PushCreatedAsync(operation);
                            break;

                        case SyncState.Updated:

                            await PushUpdatedAsync(operation);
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

        private async Task PushCreatedAsync(Operation operation)
        {
            var createOperation = new OperationDTO
            {
                ServerId = operation.ServerId,
                ServerFamilyMemberId = operation.ServerFamilyMemberId,
                Date = operation.Date,
                Type = operation.Type,
                ServerCategoryId = operation.ServerCategoryId,
                Sum = operation.Sum,
                ServerAccountFromId = operation.ServerAccountFromId,
                ServerAccountToId = operation.ServerAccountToId,
                Description = operation.Description,
                CreatedAt = operation.CreatedAt,
                UpdatedAt = operation.UpdatedAt
            };
            var createResponse = await _client.PostAsJsonAsync("api/operation", createOperation);
            if (createResponse.IsSuccessStatusCode)
            {
                var serverOperation = await createResponse.Content.ReadFromJsonAsync<OperationDTO>();
                if (serverOperation != null)
                {
                    operation.ServerId = serverOperation.ServerId;
                    operation.SyncState = SyncState.Synchronized;
                }
            }
        }

        private async Task PushUpdatedAsync(Operation operation)
        {
            var updateOperation = new OperationDTO
            {
                ServerId = operation.ServerId,
                ServerFamilyMemberId = operation.ServerFamilyMemberId,
                Date = operation.Date,
                Type = operation.Type,
                ServerCategoryId = operation.ServerCategoryId,
                Sum = operation.Sum,
                ServerAccountFromId = operation.ServerAccountFromId,
                ServerAccountToId = operation.ServerAccountToId,
                Description = operation.Description,
                CreatedAt = operation.CreatedAt,
                UpdatedAt = operation.UpdatedAt
            };
            var updateResponse = await _client.PutAsJsonAsync($"api/operation/{operation.ServerId}",
                updateOperation);
            if (updateResponse.IsSuccessStatusCode)
            {
                operation.SyncState = SyncState.Synchronized;
            }
        }

        private async Task PushDeletedAsync(Operation operation)
        {
            var deleteResponse = await _client.DeleteAsync($"api/operation/{operation.ServerId}");
            if (deleteResponse.IsSuccessStatusCode)
            {
                _context.Operations.Remove(operation);
            }
        }
    }
}
