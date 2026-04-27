using FinTrackLibrary.Models.Enums;

namespace ServerFinTrack.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }

        public int FamilyMemberId { get; set; }

        public int AccountId { get; set; }

        public string Name { get; set; }

        public DateTime DateOfStart { get; set; }

        public DateTime DateOfEnd { get; set; }

        public decimal Sum { get; set; }

        public Status Status { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public Account? Account { get; set; }

        public FinancialGoal()
        {
        }

        public FinancialGoal(int familyMemberId, int accountId, string name, DateTime dateOfStart,
            DateTime dateOfEnd, decimal sum, Status status, string? description, DateTime createdAt, 
            DateTime updatedAt)
        {
            FamilyMemberId = familyMemberId;
            AccountId = accountId;
            Name = name;
            DateOfStart = dateOfStart;
            DateOfEnd = dateOfEnd;
            Sum = sum;
            Status = status;
            Description = description;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void DeleteFinancialGoal()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
