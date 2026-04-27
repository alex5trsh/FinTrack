using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }

        public int? ServerId { get; set; }

        public int FamilyMemberId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int AccountId { get; set; }

        public int? ServerAccountId { get; set; }

        public string Name { get; set; }

        public DateTime DateOfStart { get; set; }

        public DateTime DateOfEnd { get; set; }

        public  decimal Sum { get; set; }

        public  Status Status { get; set; }

        public string? Description { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public Account? Account { get; set; }

        public FinancialGoal()
        {
        }
        
        public FinancialGoal (int? serverId, int familyMemberId, int serverFamilyMemberId, int accountId, int serverAccountId,
            string name, DateTime dateOfStart, DateTime dateOfEnd, decimal sum, Status status, string? description,
            SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            FamilyMemberId = familyMemberId;
            ServerFamilyMemberId = serverFamilyMemberId;
            AccountId = accountId;
            ServerAccountId = serverAccountId;
            Name = name;
            DateOfStart = dateOfStart;
            DateOfEnd = dateOfEnd;
            Sum = sum;
            Status = status;
            Description = description;
            SyncState = syncState;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
        
        public void CopyFinancialGoal(FinancialGoal financialGoal)
        {
            FamilyMemberId = financialGoal.FamilyMemberId;
            AccountId = financialGoal.AccountId;
            Name = financialGoal.Name;
            DateOfStart = financialGoal.DateOfStart;
            DateOfEnd = financialGoal.DateOfEnd;
            Sum = financialGoal.Sum;
            Status = financialGoal.Status;
            Description = financialGoal.Description;
            SyncState = financialGoal.SyncState;
            CreatedAt = financialGoal.CreatedAt;
        }

        public void UpdateFinancialGoal(string name, DateTime dateOfStart, DateTime dateOfEnd,
            decimal sum, Status status, string? description, DateTime updatedAt)
        {
            Name = name;
            DateOfStart = dateOfStart;
            DateOfEnd = dateOfEnd;
            Sum = sum;
            Status = status;
            Description = description;
            UpdatedAt = updatedAt;
        }

        public void SyncFinancialGoal(int? serverId, DateTime updatedAt)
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
