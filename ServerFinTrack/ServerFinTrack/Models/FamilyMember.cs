using System.ComponentModel.DataAnnotations.Schema;

namespace ServerFinTrack.Models
{
    public class FamilyMember
    {
        public int Id { get; private set; }

        public int UserId { get; set; }

        public int FamilyId { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsAccept { get; set; }

        public DateTime LastSync { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public User? User { get; set; }

        public Family? Family { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();

        public ICollection<Operation> Operations { get; set; } = new List<Operation>();

        public ICollection<FinancialGoal> FinancialGoals { get; set; } = new List<FinancialGoal>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public FamilyMember()
        {

        }
    }
}
