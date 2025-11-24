using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public class Reminder
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int? AccountId { get; set; }

        public int? CategoryId { get; set; }

        public TypeReminder Type { get; set; }

        public string Text { get; set; }

        public DateTime Date { get; set; }
        
        public TimeSpan Time { get; set; }

        public bool IsComplete { get; set; }
        
        public User? User { get; set; }

        public Account? Account { get; set; }

        public Category? Category { get; set; }

        public Reminder(int userId,  int? accountId, int? categoryId,TypeReminder type, string text, DateTime date,
            TimeSpan time)
        {
            if (accountId == null && categoryId == null)
            {
                throw new ArgumentNullException("Должен быть указан либо счет, либо категория");
            }
            else
            {
                UserId = userId;
                AccountId = accountId;
                CategoryId = categoryId;
                Type = type;
                Text = text;
                Date = date;
                Time = time;
            }
        }

    }
}
