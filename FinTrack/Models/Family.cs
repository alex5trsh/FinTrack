
namespace FinTrack.Models
{
    public class Family
    {
        public int Id { get; private set; }

        public int ServerId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();

        public Family()
        {

        }
    }
}
