using FinTrackLibrary.DTO.Family;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models.Enums;
using ServerFinTrack.Services.Confirmation;

namespace ServerFinTrack.Services
{
    public class FamilyMemberService
    {
        private readonly ServerFinTrackContext _context;

        private readonly NotificationService _notificationService;

        private readonly ConfirmationService _confirmationService;

        private readonly FamilyMigrationService _familyMigrationService;

        public FamilyMemberService(ServerFinTrackContext context, EmailService emailService)
        {
            _context = context;
            _confirmationService = new ConfirmationService(_context);
            _notificationService = new NotificationService(_confirmationService, emailService);
            _familyMigrationService = new FamilyMigrationService(_context);
        }

        public async Task<bool> UpdateAsync(int id, FamilyMemberDTO dto)
        {
            var familyMember = await _context.FamilyMembers.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (familyMember == null)
                return false;

            familyMember.FamilyId = dto.ServerFamilyId;
            familyMember.IsAdmin = dto.IsAdmin;
            familyMember.UpdatedAt = DateTime.UtcNow;

            return true;
        }

        public async Task<bool> InviteToFamily(int familyId, string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email
                && !u.FamilyMembers.Any(fm =>
                fm.FamilyId == familyId &&
                !fm.IsDeleted)
                && !u.IsDeleted);

            if (user == null )
            {
                return false;
            }

            try
            {
                await _notificationService.SendFamilyInviteAsync(user.Id, familyId, user.Email);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public async Task<bool> ConfirmInvitation(string code)
        {
            var confirmation = await _confirmationService.ValidateCodeAsync(code, ConfirmationType.FamilyInvite);

            if (confirmation == null)
                return false;

            if (confirmation.FamilyId == null)
                return false;

            var familyMember = await _context.FamilyMembers.FirstOrDefaultAsync(x => x.UserId == confirmation.UserId
                && !x.IsDeleted);

            if (familyMember == null)
                return false;

            var result = await _familyMigrationService.JoinFamilyAsync(familyMember, confirmation.UserId,
                confirmation.FamilyId.Value);
            if (!result)
                return false;
            var currentConfirmation = await _context.Confirmations.FirstOrDefaultAsync(x => x.Id == confirmation.Id
                && !x.IsUsed);
            currentConfirmation.IsUsed = true;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> LeaveFamily(int userId)
        {
            var familyMember = await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.UserId == userId && !x.IsDeleted);

            if (familyMember == null)
                return false;

            var result = await _familyMigrationService.LeaveFamilyAsync(familyMember);

            return result;
        }

        public async Task<bool> RemoveFromFamily(int removeUserId, int adminUserId)
        {
            var admin = await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.UserId == adminUserId && x.IsAdmin && !x.IsDeleted);

            if (admin == null)
                return false;

            var familyMember = await _context.FamilyMembers
                .FirstOrDefaultAsync(x => x.UserId == removeUserId && !x.IsDeleted);

            if (familyMember == null)
                return false;

            var result = await _familyMigrationService.LeaveFamilyAsync(familyMember);          

            return result;
        }        
    }
}
