
namespace ServerFinTrack.Models
{
    public class User
    {
        public int Id { get; private set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string Email { get; set; }

        public bool IsEmailConfirmed { get; set; } 

        public string PasswordHash { get; set; }

        public DateTime DateOfRegistration { get; private set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();

        public ICollection<Operation> Operations { get; set; } = new List<Operation>();

        public ICollection<FinancialGoal> FinancialGoals { get; set; } = new List<FinancialGoal>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public ICollection<EmailConfirmation> EmailConfirmations { get; set; } = new List<EmailConfirmation>();

        public User()
        {

        }

        public User(string name, string email, string passwordHash)
        {
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }
    }
}
