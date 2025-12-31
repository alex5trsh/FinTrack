using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public class Reminder
    {
        public int Id { get; private set; }

        public int UserId { get; set; }

        public int? AccountId { get; set; }

        public int? CategoryId { get; set; }

        public TypeReminder Type { get; set; }

        public string Text { get; set; }

        public DateTime Date { get; set; }
        
        public TimeSpan Time { get; set; }

        public bool IsComplete { get; set; }

        [NotMapped]
        public string FullName
        {
            get
            {
                if (Category != null && Account != null)
                    return $"{Category.Name}: {Account.Name}";
                else if (Category != null)
                    return $"{Category.Name}";
                else
                    return $"{Account.Name}";
            }
        }

        public User? User { get; set; }

        public Account? Account { get; set; }

        public Category? Category { get; set; }

        public Reminder()
        {
            
        }

        public Reminder(int userId,  int? accountId, int? categoryId,TypeReminder type, string text, DateTime date,
            TimeSpan time)
        {
            UserId = userId;
            AccountId = accountId;
            CategoryId = categoryId;
            Type = type;
            Text = text;
            Date = date;
            Time = time;

        }

        public void CopyReminder(Reminder reminder)
        {
            UserId = reminder.UserId;
            AccountId = reminder.AccountId;
            CategoryId = reminder.CategoryId;
            Type = reminder.Type;
            Text = reminder.Text;
            Date = reminder.Date;
            Time = reminder.Time;
            IsComplete= reminder.IsComplete;
        }

    }
}
