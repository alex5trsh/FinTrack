using FinTrackLibrary.Models.Enums;

namespace ServerFinTrack.Models
{
    public class Account
    {
        public int Id { get; private set; }

        public int FamilyMemberId { get; set; }

        public string Name { get; set; }

        public TypeAccount Type { get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public FinancialGoal? FinancialGoal { get; set; }

        public ICollection<Operation> OperationsFrom { get; set; } = new List<Operation>();

        public ICollection<Operation> OperationsTo { get; set; } = new List<Operation>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public Account()
        {
        }

        public Account(int familyMemberId, string name, TypeAccount type, decimal currentBalance, 
            bool isActive, DateTime createdAt, DateTime updatedAt)
        {
            FamilyMemberId = familyMemberId;
            Name = name;
            Type = type;
            CurrentBalance = currentBalance;
            IsActive = isActive;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void DeleteAccount()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
