using FinTrackLibrary.Models.Enums;

namespace ServerFinTrack.Models
{
    public class Category
    {
        public int Id { get; private set; }

        public int UserId { get; set; }

        public int? ParentCategoryId { get; set; }

        public string Name { get; set; }

        public TypeCategory Type { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public User? User { get; set; }

        public Category? ParentCategory { get; set; }

        public ICollection<Category> Subcategories { get; set; } = new List<Category>();

        public ICollection<Operation> Operations { get; set; } = new List<Operation>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public Category()
        {

        }

        public Category(int userId, int? parentCategoryId, string name, TypeCategory type)
        {
            UserId = userId;
            ParentCategoryId = parentCategoryId;
            Name = name;
            Type = type;
        }
    }
}
