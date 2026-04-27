using FinTrackLibrary.Models.Enums;

namespace ServerFinTrack.Models
{
    public class Reminder
    {
        public int Id { get; private set; }

        public int FamilyMemberId { get; set; }

        public int? AccountId { get; set; }

        public int? CategoryId { get; set; }

        public TypeReminder Type { get; set; }

        public string Text { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan Time { get; set; }

        public bool IsComplete { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public FamilyMember? FamilyMember { get; set; }

        public Account? Account { get; set; }

        public Category? Category { get; set; }

        public Reminder()
        {

        }

        public Reminder(int familyMemberId, int? accountId, int? categoryId, TypeReminder type, string text, DateTime date,
            TimeSpan time, bool isComplete, DateTime createdAt, DateTime updatedAt)
        {
            FamilyMemberId = familyMemberId;
            AccountId = accountId;
            CategoryId = categoryId;
            Type = type;
            Text = text;
            Date = date;
            Time = time;
            IsComplete = isComplete;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void DeleteReminder()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
