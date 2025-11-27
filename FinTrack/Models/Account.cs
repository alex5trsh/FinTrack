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
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Name { get; set; }

        public TypeAccount Type {  get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; }

        public User? User { get; set; }

        public FinancialGoal? FinancialGoal { get; set; }

        public ICollection<Operation> OperationsFrom { get; set; }

        public ICollection<Operation> OperationsTo { get; set; }

        public ICollection<Budget> Budgets { get; set; }

        public ICollection<Reminder> Reminders { get; set; }

        public Account()
        {
            OperationsFrom = new List<Operation>();
            OperationsTo = new List<Operation>();
            Budgets = new List<Budget>();
            Reminders = new List<Reminder>();
        }

        public Account(int userId, string name, TypeAccount type, decimal currentBalance)
        {
            UserId = userId;
            Name = name;
            Type = type;
            CurrentBalance = currentBalance;
            IsActive = true;
            OperationsFrom = new List<Operation>();
            OperationsTo = new List<Operation>();
            Budgets = new List<Budget>();
            Reminders = new List<Reminder>();
        }

    }
}
