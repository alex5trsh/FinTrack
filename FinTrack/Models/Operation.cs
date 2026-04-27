using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Models
{
    public class Operation
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int FamilyMemberId { get; set; }

        public int ServerFamilyMemberId { get; set; }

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

        public FamilyMember? FamilyMember { get; set; }

        public Category? Category { get; set; }

        public Account? AccountFrom { get; set; }

        public Account? AccountTo { get; set; }

        public Operation()
        {

        } 

        public Operation(int? serverId, int familyMemberId, int serverFamilyMemberId, DateTime date, TypeOperation type,
            int? categoryId, int? serverCategoryId, decimal sum, int? accountFromId, int? serverAccountFromId,
            int? accountToId, int? serverAccountToId, string? description,
            SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            FamilyMemberId = familyMemberId;
            ServerFamilyMemberId = serverFamilyMemberId;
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
            FamilyMemberId = operation.FamilyMemberId;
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

        public void SyncOperation(int? serverId, DateTime updatedAt)
        {
            if (serverId != null)
            {
                ServerId = serverId;
            }
            SyncState = SyncState.Synchronized;
            UpdatedAt = updatedAt;
        }
    }
}
