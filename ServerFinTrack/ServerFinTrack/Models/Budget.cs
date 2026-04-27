
namespace ServerFinTrack.Models
{
    public class Budget
    {
        public int Id { get; private set; }

        public int FamilyMemberId { get; set; }

        public int? CategoryId { get; set; }

        public int? AccountId { get; set; }

        public DateTime StartOfPeriod { get; set; }

        public DateTime EndOfPeriod { get; set; }

        public decimal LimitAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public Category? Category { get; set; }

        public Account? Account { get; set; }

        public Budget()
        {

        }

        public Budget(int familyMemberId, int? categoryId, int? accountId, DateTime startOfPeriod,
            DateTime endOfPeriod, decimal limitAmount, DateTime createdAt, DateTime updatedAt)
        {
            FamilyMemberId = familyMemberId;
            CategoryId = categoryId;
            AccountId = accountId;
            StartOfPeriod = startOfPeriod;
            EndOfPeriod = endOfPeriod;
            LimitAmount = limitAmount;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void DeleteBudget()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
