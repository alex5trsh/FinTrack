using FinTrackLibrary.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.DTO.Reminder
{
    public class ReminderDTO
    {
        public int? ServerId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int ServerFamilyId { get; set; }

        public int? ServerAccountId { get; set; }

        public int? ServerCategoryId { get; set; }

        public TypeReminder Type { get; set; }

        public string Text { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan Time { get; set; }

        public bool IsComplete { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
