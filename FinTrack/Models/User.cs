using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinTrack.Services;

namespace FinTrack.Models
{
    public class User
    {
        public int Id { get; private set;}

        public int ServerId { get; set;}

        public string Name { get; set; }

        public string Surname { get; set; }

        public string PasswordHash { get; set; }

        //public string Email { get; set; }

        //public string? AccessToken { get; set; }

        public DateTime DateOfRegistration {get; set;}

        public DateTime LastSync { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();

        public ICollection<Operation> Operations { get; set; } = new List<Operation>();

        public ICollection<FinancialGoal> FinancialGoals { get; set; } = new List<FinancialGoal>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public User()
        {

        }

        public User(string name, string surname, string password)
        {
            Name = name;
            Surname = surname;
            PasswordHash = password;
        }

        public void CopyUser(User user)
        {
            Name = user.Name;
            Surname = user.Surname;
            PasswordHash = user.PasswordHash;
        }
    }
}
