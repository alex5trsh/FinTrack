using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinTrack.Models
{
    public class Operation
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

        public DateTime Date { get; set; }

        public TypeOperation Type { get; set; }

        public int? CategoryId { get; set; }

        public int? ServerCategoryId { get; set; }

        public  decimal Sum { get; set; }

        public int? AccountFromId { get; set; }

        public int? ServerAccountFromId { get; set; }

        public int? AccountToId { get; set; }

        public int? ServerAccountToId { get; set; }

        public string? Description { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public User? User { get; set; }

        public Category? Category { get; set; }

        public Account? AccountFrom { get; set; }

        public Account? AccountTo { get; set; }

        public Operation()
        {

        } 

        public Operation(int? serverId, int userId, int serverUserId, DateTime date, TypeOperation type,
            int? categoryId, int? serverCategoryId, decimal sum, int? accountFromId, int? serverAccountFromId,
            int? accountToId, int? serverAccountToId, string? description,
            SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            UserId = userId;
            ServerUserId = serverUserId;
            Date = date;
            Type = type;
            CategoryId = categoryId;
            ServerCategoryId = serverCategoryId;
            Sum = sum;
            AccountFromId = accountFromId;
            ServerAccountFromId = serverAccountFromId;
            AccountToId = accountToId;
            ServerAccountToId = serverAccountToId;
            Description = description;
            SyncState = syncState;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void CopyOperation(Operation operation)
        {
            UserId = operation.UserId;
            Date = operation.Date;
            Type = operation.Type;
            Sum = operation.Sum;
            Category = operation.Category;
            AccountFromId = operation.AccountFromId;
            AccountToId = operation.AccountToId;
            Description = operation.Description;
            SyncState = operation.SyncState;
            CreatedAt = operation.CreatedAt;
        }

        public void UpdateOperation( DateTime date, TypeOperation type,int? categoryId,
            int? serverCategoryId, decimal sum, int? accountFromId, int? serverAccountFromId,
            int? accountToId, int? serverAccountToId, string? description, DateTime updatedAt)
        {
            Date = date;
            Type = type;
            CategoryId = categoryId;
            ServerCategoryId = serverCategoryId;
            Sum = sum;
            AccountFromId = accountFromId;
            ServerAccountFromId = serverAccountFromId;
            AccountToId = accountToId;
            ServerAccountToId = serverAccountToId;
            Description = description;
            UpdatedAt = updatedAt;
        }
    }
}
