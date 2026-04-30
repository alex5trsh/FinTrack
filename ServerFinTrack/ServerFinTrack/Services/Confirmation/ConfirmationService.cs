using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models.Enums;

namespace ServerFinTrack.Services.Confirmation
{
    public class ConfirmationService
    {
        private readonly ServerFinTrackContext _context;

        public ConfirmationService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<string> CreateCodeAsync(int userId, ConfirmationType type, int? familyId, int minutes = 30)
        {
            var oldCodes = _context.Confirmations
                .Where(x => x.UserId == userId 
                && x.Type == type 
                && !x.IsUsed);

            _context.Confirmations.RemoveRange(oldCodes);

            var code = CodeHelper.GenerateCode();
            var codeHash = CodeHelper.Hash(code);

            var confirmation = new Models.Confirmation
            {
                UserId = userId,
                CodeHash = codeHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(minutes),
                IsUsed = false,
                Type = type,
                FamilyId = familyId,
            };

            _context.Confirmations.Add(confirmation);
            await _context.SaveChangesAsync();

            return code;
        }

        public async Task<Models.Confirmation> ValidateCodeAsync(string code, ConfirmationType type)
        {
            var codeHash = CodeHelper.Hash(code);

            var confirmation = await _context.Confirmations
                .FirstOrDefaultAsync(x => x.CodeHash == codeHash 
                && x.Type == type
                && !x.IsUsed 
                && x.ExpiresAt > DateTime.UtcNow);

            if (confirmation == null)
                return null;

            return confirmation;
        }
    }
}
