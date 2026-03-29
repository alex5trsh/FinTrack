using FinTrackLibrary.Models.Enums;

namespace ServerFinTrack.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }

        public int UserId { get; set; }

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

        public User? User { get; set; }

        public Account? Account { get; set; }

        public FinancialGoal()
        {
        }

        public FinancialGoal(int userId, int accountId, string name, DateTime dateOfStart,
            DateTime dateOfEnd, decimal sum, Status status, string? description)
        {
            UserId = userId;
            AccountId = accountId;
            Name = name;
            DateOfStart = dateOfStart;
            DateOfEnd = dateOfEnd;
            Sum = sum;
            Status = status;
            Description = description;
        }
    }
}
