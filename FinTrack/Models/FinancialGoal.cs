using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int AccountId { get; set; }
  
        public string Name { get; set; }

        public DateTime DateOfStart { get; set; }

        public DateTime DateOfEnd { get; set; }

        public  decimal Sum { get; set; }

        public  Status Status { get; set; }

        public string? Description { get; set; }

        public User User { get; set; }

        public Account Account { get; set; }

        public FinancialGoal(int userId, int accountId, string name, DateTime dateOfStart,
            DateTime dateOfEnd, decimal sum, string? description)
        {
            UserId = userId;
            AccountId = accountId;
            Name = name;
            DateOfStart = dateOfStart;
            DateOfEnd = dateOfEnd;
            Sum = sum;
            Status = Status.В_процессе;
            Description = description;

        }
    }
}
