
namespace FinTrack.Models
{
    public class User
    {
        public int Id { get; private set; }

        public int ServerId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public bool IsEmailConfirmed { get; set; }

        public string? PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();

        public User()
        {

        }

        public User(int serverId, string name, string email, bool isEmailConfirmed, string? passwordHash,
            DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            Name = name;
            Email = email;
            IsEmailConfirmed = isEmailConfirmed;
            PasswordHash = passwordHash;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void CopyUser(User user)
        {
            Name = user.Name;
            Email = user.Email;
            IsEmailConfirmed = user.IsEmailConfirmed;
            PasswordHash = user.PasswordHash;
            CreatedAt = user.CreatedAt;
        }
    }
}
