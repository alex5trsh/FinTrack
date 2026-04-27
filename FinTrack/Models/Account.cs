using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Models
{
    public class Account
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int FamilyMemberId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public string Name { get; set; }

        public TypeAccount Type {  get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public FinancialGoal? FinancialGoal { get; set; }
        
        public ICollection<Operation> OperationsFrom { get; set; } = new List<Operation>();

        public ICollection<Operation> OperationsTo { get; set; } = new List<Operation>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public Account()
        {
        }

        public Account(int? serverId, int familyMemberId, int serverFamilyMemberId, string name,TypeAccount type, 
            decimal currentBalance, bool isActive, SyncState syncState, DateTime createdAt, 
            DateTime updatedAt)
        {
            ServerId = serverId;
            FamilyMemberId = familyMemberId;
            ServerFamilyMemberId = serverFamilyMemberId;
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
            FamilyMemberId = account.FamilyMemberId;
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

        public void SyncAccount (int? serverId, DateTime updatedAt)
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
