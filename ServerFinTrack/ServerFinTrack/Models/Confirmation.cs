using ServerFinTrack.Models.Enums;

namespace ServerFinTrack.Models
{
    public class Confirmation
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string CodeHash { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }

        public ConfirmationType Type { get; set; }

        public int? FamilyId { get; set; }

        public User? User { get; set; }
    }
}
