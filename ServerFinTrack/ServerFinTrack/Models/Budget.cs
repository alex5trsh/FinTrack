
namespace ServerFinTrack.Models
{
    public class Budget
    {
        public int Id { get; private set; }

        public int UserId { get; set; }

        public int? CategoryId { get; set; }

        public int? AccountId { get; set; }

        public DateTime StartOfPeriod { get; set; }

        public DateTime EndOfPeriod { get; set; }

        public decimal LimitAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public User? User { get; set; }

        public Category? Category { get; set; }

        public Account? Account { get; set; }

        public Budget()
        {

        }

        public Budget(int userId, int? categoryId, int? accountId, DateTime startOfPeriod,
            DateTime endOfPeriod, decimal limitAmount)
        {
            UserId = userId;
            CategoryId = categoryId;
            AccountId = accountId;
            StartOfPeriod = startOfPeriod;
            EndOfPeriod = endOfPeriod;
            LimitAmount = limitAmount;
        }
    }
}
