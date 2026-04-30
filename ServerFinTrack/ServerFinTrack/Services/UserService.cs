using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using FinTrackLibrary.DTO.User;
using FinTrackLibrary.Services;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models.Enums;
using ServerFinTrack.Services.Confirmation;

namespace ServerFinTrack.Services
{
    public class UserService
    {
        private readonly ServerFinTrackContext _context;

        private readonly NotificationService _notificationService;

        private readonly EmailService _emailService;

        private readonly ConfirmationService _confirmationService;

        public UserService(ServerFinTrackContext context, EmailService emailService)
        {
            _context = context;
            _confirmationService = new ConfirmationService(_context);
            _emailService = emailService;
            _notificationService = new NotificationService(_confirmationService, _emailService);
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email && !u.IsDeleted);
        }

        public async Task<AuthResponse> ChangeEmailAsync(EmailConfirmationDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.UserId
                && !x.IsDeleted);

            if (user == null)
                return null;

            user.Email = dto.Email;
            user.UpdatedAt = DateTime.UtcNow;
            user.IsEmailConfirmed = false;
            await _context.SaveChangesAsync();

            try
            {
                await _notificationService.SendEmailConfirmationAsync(user.Id, user.Email);
            }
            catch
            {

            }

            return new AuthResponse
            {
                Id = user.Id,
                Name = user.Name,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsEmailConfirmed = user.IsEmailConfirmed
            };
        }

        public async Task<bool> SendConfirmationAsync(EmailConfirmationDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.UserId
                && x.Email == dto.Email
                && !x.IsDeleted);

            if (user == null)
                return false;

            try
            {
                await _notificationService.SendEmailConfirmationAsync(user.Id, user.Email);
            }
            catch
            {
                return false;
            }

            return true;
        }


        public async Task<AuthResponse> ConfirmEmailAsync(string code)
        {
            var confirmation = await _confirmationService.ValidateCodeAsync(code, ConfirmationType.EmailConfirmation);

            if (confirmation == null) 
                return null;

            var user = await _context.Users.FindAsync(confirmation.UserId);

            if (user == null)
                return null;

            user.IsEmailConfirmed = true;
            user.UpdatedAt = DateTime.UtcNow;
            confirmation.IsUsed = true;

            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Id = user.Id,
                Name = user.Name,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsEmailConfirmed = user.IsEmailConfirmed,
            };
        }

        public async Task<bool> UpdateAsync(UserDTO dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == dto.ServerId.Value
                && !x.IsDeleted);

            if (user == null)
                return false;

            user.Name = dto.Name;
            user.Email = dto.Email;
            if (dto.Password != null) 
            { 
               user.PasswordHash = PasswordHelper.HashPassword(dto.Password);
            }
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
     ]
        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user == null) 
                return false;

            var familyMembers = await _context.FamilyMembers.Where(x => x.UserId == id 
            && !x.IsDeleted).ToListAsync();

            if (familyMembers.Count() == 0)
                return false;

            var familyIds = familyMembers.Select(fm => fm.FamilyId).ToList();
            var familyMemberIds = familyMembers.Select(fm => fm.Id).ToList();

            var reminders = await _context.Reminders
                .Where(r => familyMemberIds.Contains(r.FamilyMemberId) && !r.IsDeleted) 
                .ToListAsync();

            foreach (var r in reminders)
                r.DeleteReminder();

            var budgets = await _context.Budgets
                .Where(r => familyMemberIds.Contains(r.FamilyMemberId) && !r.IsDeleted)
                .ToListAsync();

            foreach (var r in budgets)
                r.DeleteBudget();

            var financialGoals = await _context.FinancialGoals
                .Where(r => familyMemberIds.Contains(r.FamilyMemberId) && !r.IsDeleted)
                .ToListAsync();

            foreach (var r in financialGoals)
                r.DeleteFinancialGoal();

            var operations = await _context.Operations
                .Where(r => familyMemberIds.Contains(r.FamilyMemberId) && !r.IsDeleted)
                .ToListAsync();

            foreach (var r in operations)
                r.DeleteOperation();

            var accounts = await _context.Accounts
                .Where(r => familyMemberIds.Contains(r.FamilyMemberId) && !r.IsDeleted)
                .ToListAsync();

            foreach (var r in accounts)
                r.DeleteAccount();

            var categories = await _context.Categories
                .Where(r => familyIds.Contains(r.FamilyId) && !r.IsDeleted)
                .ToListAsync();

            foreach (var r in categories)
                r.DeleteCategory();


            foreach (var f in familyMembers)
                f.DeleteFamilyMember();

            var families = await _context.Families
                .Where(r => familyIds.Contains(r.Id) && !r.IsDeleted)
                .ToListAsync();

            foreach (var r in families)
                r.DeleteFamily();

            user.DeleteUser();
            
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
