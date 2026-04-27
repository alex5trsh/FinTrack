
namespace ServerFinTrack.Models
{
    public class Family
    {
        public int Id { get; private set; }

        public DateTime LastSync { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();

        public Family()
        {

        }

        public void DeleteFamily()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
