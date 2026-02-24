using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        public Category(int userId, int? parentCategoryId, string name, TypeCategory type)
        {
            UserId = userId;
            ParentCategoryId = parentCategoryId;
            Name = name;
            Type = type;
        }

        public void CopyCategory(Category category)
        {
            UserId = category.UserId;
            ParentCategoryId = category.ParentCategoryId;
            Name = category.Name;
            Type = category.Type;
        }
    }
}
