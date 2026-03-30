using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Validation;
using FinTrackLibrary.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services.Core.Reminders
{
    public class ReminderService
    {
        private readonly FinTrackContext _context;

        public ReminderService(FinTrackContext context) 
        {
            _context = context;
        }

        public void CreateReminder(Account? account, Category? category, TypeReminder type, string text)
        {
            DateTime date = DateTime.Today;
            TimeSpan time = new TimeSpan(DateTime.Now.Hour + 1, 0, 0);
            if (!ValueValidator.CheckIntNumberInRange(time.Hours, 6, 23))
            {
                date = DateTime.Today.AddDays(1);
                time = new TimeSpan(7, 0, 0);
            }
            var idAccount = account?.Id;
            var idCategory = category?.Id;
            var reminder = new Reminder(Session.CurrentUserId, idAccount, idCategory, type, text, date,
                    time);
            reminder.SyncState = SyncState.Created;
            reminder.UpdatedAt = DateTime.UtcNow;
            _context.Reminders.Add(reminder);
            _context.SaveChanges();

        }
    }
}
