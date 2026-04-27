
namespace FinTrack.Models
{
    public class Family
    {
        public int Id { get; private set; }

        public int ServerId { get; set; }

        public DateTime LastSync { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();

        public Family(int serverId, DateTime createdAt)
        {
            ServerId = serverId;
            CreatedAt = createdAt;
        }

        public Family()
        {

        }
    }
}
