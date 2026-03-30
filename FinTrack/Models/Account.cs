using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;

namespace FinTrack.Models
{
    public class Account
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

        public string Name { get; set; }

        public TypeAccount Type {  get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public User? User { get; set; }

        public FinancialGoal? FinancialGoal { get; set; }
        
        public ICollection<Operation> OperationsFrom { get; set; } = new List<Operation>();

        public ICollection<Operation> OperationsTo { get; set; } = new List<Operation>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public Account()
        {
        }

        public Account(int? serverId, int userId, int serverUserId, string name,TypeAccount type, 
            decimal currentBalance, bool isActive, SyncState syncState, DateTime createdAt, 
            DateTime updatedAt)
        {
            ServerId = serverId;
            UserId = userId;
            ServerUserId = serverUserId;
            Name = name;
            Type = type;
            CurrentBalance = currentBalance;
            IsActive = isActive;
            SyncState = syncState;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;          
        }

        public void CopyAccount(Account account)
        {
            UserId = account.UserId;
            Name = account.Name;
            Type = account.Type;
            CurrentBalance = account.CurrentBalance;
            IsActive = account.IsActive;
            SyncState   = account.SyncState;
            CreatedAt = account.CreatedAt;
        }

        public void UpdateAccount(string name, TypeAccount type, decimal currentBalance, bool isActive, 
            DateTime updatedAt)
        {
            Name = name;
            Type = type;
            CurrentBalance = currentBalance;
            IsActive = isActive;
            UpdatedAt = updatedAt;
        }
    }
}
