using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models
{
    public class Reminder
    {
        public int Id { get; private set; }

        public int? ServerId { get; set; }

        public int UserId { get; set; }

        public int ServerUserId { get; set; }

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
            SyncState = SyncState.Created;
            UpdatedAt = DateTime.UtcNow;
        }

        public Reminder(int? serverId, int userId, int serverUserId, int? accountId, int? serverAccountId,
            int? categoryId, int? serverCategoryId, TypeReminder type, string text, DateTime date, TimeSpan time,
            bool isComplete, SyncState syncState, DateTime createdAt, DateTime updatedAt)
        {
            ServerId = serverId;
            UserId = userId;
            ServerUserId = serverUserId;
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
            UserId = reminder.UserId;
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

    }
}
