using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class Category
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int FamilyId { get; set; }

        public int ServerFamilyId { get; set; }

        public int? ParentCategoryId { get; set; }

        public int? ServerParentCategoryId { get; set; }

        public string Name { get; set; }

        public TypeCategory Type { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public Family? Family { get; set; }

        public Category? ParentCategory { get; set; }

        [NotMapped]
        public string FullName 
        {
            get
            {
                if (ParentCategory != null)
                    return $"{ParentCategory.Name}: {Name}";
                else
                    return $"{Name}";
            }
        }

        public ICollection<Category> Subcategories { get; set; } = new List<Category>();

        public ICollection<Operation> Operations { get; set; } = new List<Operation>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public Category()
        {

        }

        public Category(int? serverId, int familyId, int serverFamilyId, int? parentCategoryId, int? serverParentCategoryId,
            string name, TypeCategory type, SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            FamilyId = familyId;
            ServerFamilyId = serverFamilyId;
            ParentCategoryId = parentCategoryId;
            ServerParentCategoryId = serverParentCategoryId;
            Name = name;
            Type = type;
            SyncState = syncState;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void CopyCategory(Category category)
        {
            FamilyId = category.FamilyId;
            ParentCategoryId = category.ParentCategoryId;
            Name = category.Name;
            Type = category.Type;
            SyncState = category.SyncState;
            CreatedAt = category.CreatedAt;
        }

        public void UpdateCategory(int? parentCategoryId, int? serverParentCategoryId, string name, 
            TypeCategory type, DateTime updatedAt)
        {
            ParentCategoryId = parentCategoryId;
            ServerParentCategoryId = serverParentCategoryId;
            Name = name;
            Type = type;
            UpdatedAt = updatedAt;
        }

        public void SyncCategory(int? serverId, int? serverParentCategoryId,DateTime updatedAt)
        {
            if (serverId != null)
            {
                ServerId = serverId;
            }
            ServerParentCategoryId = serverParentCategoryId;
            SyncState = SyncState.Synchronized;
            UpdatedAt = updatedAt;
        }
    }
}
