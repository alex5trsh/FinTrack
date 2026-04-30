using FinTrackLibrary.DTO.Reminder;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class ReminderService
    {
        private readonly ServerFinTrackContext _context;

        public ReminderService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<List<ReminderDTO>> GetAsync(int familyId)
        {
            return await _context.Reminders.Where(a => a.FamilyMember.FamilyId == familyId
                && !a.IsDeleted)
                .Select(a => new ReminderDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerAccountId = a.AccountId,
                    ServerCategoryId = a.CategoryId,
                    Type = a.Type,
                    Text = a.Text,
                    Date = a.Date,
                    Time = a.Time,
                    IsComplete = a.IsComplete,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<ReminderPullDTO> GetAsync(int familyId, DateTime lastSync)
        {
            var reminders = new ReminderPullDTO();
            reminders.UpdatedReminders = await _context.Reminders.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new ReminderDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,

                    ServerAccountId = a.AccountId,
                    ServerCategoryId = a.CategoryId,
                    Type = a.Type,
                    Text = a.Text,
                    Date = a.Date,
                    Time = a.Time,
                    IsComplete = a.IsComplete,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            reminders.DeletedReminderIds = await _context.Reminders.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return reminders;
        }

        public async Task<ReminderDTO> CreateAsync(ReminderDTO dto)
        {
            if (!await IsReminderUniqueAsync(dto.ServerFamilyMemberId, dto.ServerAccountId, dto.ServerCategoryId,
                dto.Type, dto.Text, dto.Date, dto.Time, dto.IsComplete))
            {
                return null;
            }

            var reminder = new Reminder(dto.ServerFamilyMemberId, dto.ServerAccountId, dto.ServerCategoryId,
                dto.Type, dto.Text, dto.Date, dto.Time, dto.IsComplete, dto.CreatedAt, DateTime.UtcNow);
            _context.Reminders.Add(reminder);
            await _context.SaveChangesAsync();

            return new ReminderDTO
            {
                ServerId = reminder.Id,
                ServerFamilyMemberId = reminder.FamilyMemberId,
                ServerAccountId = reminder.AccountId,
                ServerCategoryId = reminder.CategoryId,
                Type = reminder.Type,
                Text = reminder.Text,
                Date = reminder.Date,
                Time = reminder.Time,
                IsComplete = reminder.IsComplete,
                CreatedAt = reminder.CreatedAt,
                UpdatedAt = reminder.UpdatedAt
            };
        }

        public async Task<DateTime?> UpdateAsync(ReminderDTO dto)
        {
            if (dto.ServerId == null)
            {
                return null;
            }

            var reminder = await _context.Reminders.FirstOrDefaultAsync(x => x.Id == dto.ServerId.Value
                && !x.IsDeleted);

            if (reminder == null)
                return null;

            reminder.AccountId = dto.ServerAccountId;
            reminder.CategoryId = dto.ServerCategoryId;
            reminder.Type = dto.Type;
            reminder.Text = dto.Text;
            reminder.Date = dto.Date;
            reminder.Time = dto.Time;
            reminder.IsComplete = dto.IsComplete;
            reminder.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return reminder.UpdatedAt;
        }
     
        public async Task<bool> DeleteAsync(int id)
        {
            var reminder = await _context.Reminders.FirstOrDefaultAsync(a => a.Id == id
            && !a.IsDeleted);

            if (reminder == null)
                return false;

            reminder.IsDeleted = true;
            reminder.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsReminderUniqueAsync(int familyMemberId, int? accountId, int? categoryId, 
            TypeReminder type, string text, DateTime date, TimeSpan time, bool isComplete)
        {
            return !await _context.Reminders.AnyAsync(c =>
                c.FamilyMemberId == familyMemberId
                && c.AccountId == accountId
                && c.CategoryId == categoryId
                && c.Type == type
                && c.Text == text
                && c.Date == date
                && c.Time == time
                && c.IsComplete == isComplete);
        }
    }
}
