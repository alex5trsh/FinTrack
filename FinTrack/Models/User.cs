using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string Password { get; set; }

        public DateTime DateOfRegistration { get; set; }

        public ICollection<Account> Accounts { get; set; }

        public ICollection<Category> Categories { get; set; }

        public ICollection<Operation> Operations { get; set; }

        public ICollection<FinancialGoal> FinancialGoals { get; set; }

        public ICollection<Budget> Budgets { get; set; }

        public ICollection<Reminder> Reminders { get; set; }

        public User()
        {
            Accounts = new List<Account>();
            Categories = new List<Category>();
            Operations = new List<Operation>();
            FinancialGoals = new List<FinancialGoal>();
            Budgets = new List<Budget>();
            Reminders = new List<Reminder>();
        }

        public User(string name, string surname, string password)
        {
            Name = name;
            Surname = surname;
            Password = password;
            Accounts = new List<Account>();
            Categories = new List<Category>();
            Operations = new List<Operation>();
            FinancialGoals = new List<FinancialGoal>();
            Budgets = new List<Budget>();
            Reminders = new List<Reminder>();
        }
    }
}
