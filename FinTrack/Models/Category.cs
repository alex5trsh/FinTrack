using FinTrack.Models.Enums;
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
        public int Id { get; set; }

        public int UserId { get; set; }

        public int? ParentCategoryId { get; set; }

        public string Name { get; set; }

        public TypeCategory Type { get; set; }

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

        public ICollection<Category> Subcategories { get; set; }

        public ICollection<Operation> Operations { get; set; }

        public ICollection<Budget> Budgets { get; set; }

        public ICollection<Reminder> Reminders { get; set; }

        public Category()
        {
            Subcategories = new List<Category>();
            Operations = new List<Operation>();
            Budgets = new List<Budget>();
            Reminders = new List<Reminder>();
        }

        public Category(int userId, int? parentCategoryId, string name, TypeCategory type)
        {
            UserId = userId;
            ParentCategoryId = parentCategoryId;
            Name = name;
            Type = type;
            Subcategories = new List<Category>();
            Operations = new List<Operation>();
            Budgets = new List<Budget>();
            Reminders = new List<Reminder>();
        }

        public void CopyCategory(Category category)
        {
            UserId = category.UserId;
            ParentCategoryId = category.ParentCategoryId;
            Name = category.Name;
            Type = category.Type;
        }

        internal object AsNoTracking()
        {
            throw new NotImplementedException();
        }
    }
}
