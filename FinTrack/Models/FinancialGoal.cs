using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;

namespace FinTrack.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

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

        public User? User { get; set; }

        public Account? Account { get; set; }

        public FinancialGoal()
        {
        }
        
        public FinancialGoal (int? serverId, int userId, int serverUserId, int accountId, int serverAccountId,
            string name, DateTime dateOfStart, DateTime dateOfEnd, decimal sum, Status status, string? description,
            SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            UserId = userId;
            ServerUserId = serverUserId;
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
            UserId = financialGoal.UserId;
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
    }
}
