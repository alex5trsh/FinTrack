using FinTrack.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class Budget
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int FamilyMemberId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int? CategoryId { get; set; }

        public int? ServerCategoryId { get; set; }

        public int? AccountId { get; set; }

        public int? ServerAccountId { get; set; }

        public DateTime StartOfPeriod { get; set; }

        public DateTime EndOfPeriod { get; set; }

        public decimal LimitAmount { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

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

        public FamilyMember? FamilyMember { get; set; }

        public Category? Category { get; set; }

        public Account? Account { get; set; }

        public Budget()
        {

        }

        public Budget(int? serverId, int familyMemberId, int serverFamilyMemberId, int? categoryId, int? serverCategoryId,
            int? accountId, int? serverAccountId, DateTime startOfPeriod, DateTime endOfPeriod, decimal limitAmount,
            SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            FamilyMemberId = familyMemberId;
            ServerFamilyMemberId = serverFamilyMemberId;
            CategoryId = categoryId;
            ServerCategoryId = serverCategoryId;
            AccountId = accountId;
            ServerAccountId = serverAccountId;
            StartOfPeriod = startOfPeriod;
            EndOfPeriod = endOfPeriod;
            LimitAmount = limitAmount;
            SyncState = syncState;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void CopyBudget(Budget budget)
        {
            FamilyMemberId = budget.FamilyMemberId;
            CategoryId = budget.CategoryId;
            AccountId = budget.AccountId;
            StartOfPeriod = budget.StartOfPeriod;
            EndOfPeriod = budget.EndOfPeriod;
            LimitAmount = budget.LimitAmount;
            SyncState = budget.SyncState;
            CreatedAt = budget.CreatedAt;
        }       

        public void UpdateBudget(int? categoryId, int? serverCategoryId,int? accountId, int? serverAccountId, 
            DateTime startOfPeriod, DateTime endOfPeriod, decimal limitAmount, DateTime updatedAt)
        {
            CategoryId = categoryId;
            ServerCategoryId = serverCategoryId;
            AccountId = accountId;
            ServerAccountId = serverAccountId;
            StartOfPeriod = startOfPeriod;
            EndOfPeriod = endOfPeriod;
            LimitAmount = limitAmount;
            UpdatedAt = updatedAt;
        }

        public void SyncBudget(int? serverId, DateTime updatedAt)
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
