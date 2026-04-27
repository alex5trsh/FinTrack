
namespace ServerFinTrack.Models
{
    public class User
    {
        public int Id { get; private set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public bool IsEmailConfirmed { get; set; } 

        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();

        public ICollection<Confirmation> Confirmations { get; set; } = new List<Confirmation>();

        public User()
        {

        }

        public User(string name, string email, string passwordHash)
        {
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        public void DeleteUser()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
