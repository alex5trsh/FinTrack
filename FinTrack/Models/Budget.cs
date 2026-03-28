using FinTrack.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class Budget
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

        public int? CategoryId { get; set; }

        public int? ServerCategoryId { get; set; }

        public int? AccountId { get; set; }

        public int? ServerAccountId { get; set; }

        public DateTime StartOfPeriod { get; set; }

        public DateTime EndOfPeriod { get; set; }

        public decimal LimitAmount { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime UpdatedAt { get; set; }
        [NotMapped]
        public decimal Spent { get; set; }

        [NotMapped]
        public decimal Remaining { get; set; }

        [NotMapped]
        public bool IsExceeded { get; set; }

        [NotMapped]
        public string FullName
        {
            get
            {
                if (Category != null && Account != null)
                    return $"{Category.Name}: {Account.Name}";
                else if (Category != null)
                    return $"{Category.Name}";
                else
                    return $"{Account.Name}";
            }
        }

        public User? User { get; set; }

        public Category? Category { get; set; }

        public Account? Account { get; set; }

        public Budget()
        {

        }

        public Budget(int userId, int? categoryId, int? accountId, DateTime startOfPeriod, 
            DateTime endOfPeriod, decimal limitAmount) 
        { 
            UserId=userId;
            CategoryId=categoryId;
            AccountId=accountId;
            StartOfPeriod=startOfPeriod;
            EndOfPeriod=endOfPeriod;
            LimitAmount=limitAmount;
        }

        public void CopyBudget(Budget budget)
        {
            UserId = budget.UserId;
            CategoryId = budget.CategoryId;
            AccountId = budget.AccountId;
            StartOfPeriod = budget.StartOfPeriod;
            EndOfPeriod = budget.EndOfPeriod;
            LimitAmount = budget.LimitAmount;
            SyncState = budget.SyncState;
        }

    }
}
