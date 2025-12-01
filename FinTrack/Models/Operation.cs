using FinTrack.Models.Enums;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinTrack.Models
{
    public class Operation
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        
        public DateTime Date { get; set; }

        public TypeOperation Type { get; set; }

        public int? CategoryId { get; set; }

        public  decimal Sum { get; set; }

        public int? AccountFromId { get; set; }

        public int? AccountToId { get; set; }

        public string? Description { get; set; }

        public User? User { get; set; }

        public Category? Category { get; set; }

        public Account? AccountFrom { get; set; }

        public Account? AccountTo { get; set; }

        public Operation(int userId, DateTime date, TypeOperation type, decimal sum, 
            int accountFromId, int accountToId, string description)
        {
            UserId = userId;
            Date = date;
            Type = type;
            Sum = sum;
            AccountFromId = accountFromId;
            AccountToId= accountToId;
            Description = description; 
        }

        public Operation(int userId, DateTime date, TypeOperation type, int categoryId, decimal sum,
            int accountId, string? description)
        {
            UserId = userId;
            Date = date;
            Type = type;
            CategoryId = categoryId;
            Sum = sum;
            Description = description;
            if(type==TypeOperation.Доход)
            {
                AccountFromId = null;
                AccountToId = accountId;
            }
            else if (type == TypeOperation.Расход)
            {
                AccountFromId = accountId;
                AccountToId = null;
            }
        }

        public Operation()
        {

        }

        public void CopyOperation(Operation operation)
        {
            UserId = operation.UserId;
            Date = operation.Date;
            Type = operation.Type;
            Sum = operation.Sum;
            Category = operation.Category;
            AccountFromId = operation.AccountFromId;
            AccountToId = operation.AccountToId;
            Description = operation.Description;
        }
    }
}
