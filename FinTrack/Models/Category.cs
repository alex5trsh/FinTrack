using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public class Category
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int? ParentCategoryId { get; set; }

        public string Name { get; set; }

        public TypeOperation Type { get; set; }

        public User? User { get; set; }

        public Category? ParentCategory { get; set; }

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

        public Category(int userId, int? parentCategoryId, string name, TypeOperation type)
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

    }
}
