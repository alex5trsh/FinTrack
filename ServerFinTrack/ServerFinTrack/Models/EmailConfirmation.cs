namespace ServerFinTrack.Models
{
    public class EmailConfirmation
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string TokenHash { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }

        public User? User { get; set; }
    }
}
