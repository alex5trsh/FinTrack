using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class Reminder
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int FamilyMemberId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int? AccountId { get; set; }

        public int? ServerAccountId { get; set; }

        public int? CategoryId { get; set; }

        public int? ServerCategoryId { get; set; }

        public TypeReminder Type { get; set; }

        public string Text { get; set; }

        public DateTime Date { get; set; }
        
        public TimeSpan Time { get; set; }

        public bool IsComplete { get; set; }

        public SyncState SyncState { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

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

        public FamilyMember? FamilyMember { get; set; }

        public Account? Account { get; set; }

        public Category? Category { get; set; }

        public Reminder()
        {
            
        }

        public Reminder(int familyMemberId,  int? accountId, int? categoryId,TypeReminder type, string text, DateTime date,
            TimeSpan time)
        {
            FamilyMemberId = familyMemberId;
            AccountId = accountId;
            CategoryId = categoryId;
            Type = type;
            Text = text;
            Date = date;
            Time = time;
            SyncState = SyncState.Created;
            UpdatedAt = DateTime.UtcNow;
        }

        public Reminder(int? serverId, int familyMemberId, int serverFamilyMemberId, int? accountId, int? serverAccountId,
            int? categoryId, int? serverCategoryId, TypeReminder type, string text, DateTime date, TimeSpan time,
            bool isComplete, SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            FamilyMemberId = familyMemberId;
            ServerFamilyMemberId = serverFamilyMemberId;
            AccountId = accountId;
            ServerAccountId = serverAccountId;
            CategoryId = categoryId;
            ServerCategoryId = serverCategoryId;
            Type = type;
            Text = text;
            Date = date;
            Time = time;
            IsComplete = isComplete;
            SyncState = syncState;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public void CopyReminder(Reminder reminder)
        {
            FamilyMemberId = reminder.FamilyMemberId;
            AccountId = reminder.AccountId;
            CategoryId = reminder.CategoryId;
            Type = reminder.Type;
            Text = reminder.Text;
            Date = reminder.Date;
            Time = reminder.Time;
            IsComplete= reminder.IsComplete;
            SyncState = reminder.SyncState;
            CreatedAt = reminder.CreatedAt;
        }       

        public void UpdateReminder( int? accountId, int? serverAccountId, int? categoryId, int? serverCategoryId, 
            TypeReminder type, string text, DateTime date, TimeSpan time, bool isComplete,DateTime updatedAt)
        {
            AccountId = accountId;
            ServerAccountId = serverAccountId;
            CategoryId = categoryId;
            ServerCategoryId = serverCategoryId;
            Type = type;
            Text = text;
            Date = date;
            Time = time;
            IsComplete = isComplete;
            UpdatedAt = updatedAt;
        }

        public void SyncReminder(int? serverId, DateTime updatedAt)
        {
            if (serverId != null)
            {
                ServerId = serverId;
            }
            SyncState = SyncState.Synchronized;
            UpdatedAt = updatedAt;
        }

    }
}
