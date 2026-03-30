using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class Category
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

        public int? ParentCategoryId { get; set; }

        public int? ServerParentCategoryId { get; set; }

        public string Name { get; set; }

        public TypeCategory Type { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        public User? User { get; set; }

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

        public Category(int? serverId, int userId, int serverUserId, int? parentCategoryId, int? serverParentCategoryId,
            string name, TypeCategory type, SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            UserId = userId;
            ServerUserId = serverUserId;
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
            UserId = category.UserId;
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
    }
}
