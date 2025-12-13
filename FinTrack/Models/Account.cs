using Azure;
using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public class Account
    {
        public int Id { get; private set; }

        public int UserId { get; set; }

        public string Name { get; set; }

        public TypeAccount Type {  get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; }

        public User? User { get; set; }

        public FinancialGoal? FinancialGoal { get; set; }
        
        public ICollection<Operation> OperationsFrom { get; set; } = new List<Operation>();

        public ICollection<Operation> OperationsTo { get; set; } = new List<Operation>();

        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();

        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

        public Account()
        {
        }

        public Account(int userId, string name, TypeAccount type, decimal currentBalance)
        {
            UserId = userId;
            Name = name;
            Type = type;
            CurrentBalance = currentBalance;
            IsActive = true;
        }

        public void CopyAccount(Account account)
        {
            UserId = account.UserId;
            Name = account.Name;
            Type = account.Type;
            CurrentBalance = account.CurrentBalance;
            IsActive = account.IsActive;
        }
    }
}
