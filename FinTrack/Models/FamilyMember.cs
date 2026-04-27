using FinTrack.UI;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class FamilyMember
    {
        public int Id { get; private set; }

        public int ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

        public int FamilyId { get; set; }

        public int ServerFamilyId { get; set; }

        public bool IsAdmin { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [NotMapped]
        public string Name
        {
            get
            {
                if (User != null)
                    return $"{User.Name}";
                else
                    return "";
            }
        }

        [NotMapped]
        public string Email
        {
            get
            {
                if (User != null)
                    return $"{EmailMasker.MaskEmail(User.Email)}";
                else
                    return "";
            }
        }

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

        public FamilyMember(int serverId, int userId, int serverUserId, int familyId, int serverFamilyId, bool isAdmin,
            DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            UserId = userId;
            ServerUserId = serverUserId;
            FamilyId = familyId;
            ServerFamilyId = serverFamilyId;
            IsAdmin = isAdmin;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void UpdateFamilyMember(bool isAdmin, DateTime updatedAt)
        {
            IsAdmin = isAdmin;
            UpdatedAt = updatedAt;
        }
    }
}
