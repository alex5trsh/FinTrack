using FinTrackLibrary.DTO.User;
using FinTrackLibrary.Services;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;

namespace ServerFinTrack.Services
{
    public class UserService
    {
        private readonly ServerFinTrackContext _context;

        public UserService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateAsync(int id, UserDTO dto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;


            user.Name = dto.Name;
            user.Email = dto.Email;
            if (dto.Password != null) 
            { 
               user.PasswordHash = PasswordHelper.HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users
            .Include(u => u.Accounts)
            .Include(u => u.Categories)
            .Include(u => u.Operations)
            .Include(u => u.FinancialGoals)
            .Include(u => u.Budgets)
            .Include(u => u.Reminders)
            .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return false;

            _context.Accounts.RemoveRange(user.Accounts);
            _context.Categories.RemoveRange(user.Categories);
            _context.Operations.RemoveRange(user.Operations);
            _context.FinancialGoals.RemoveRange(user.FinancialGoals);
            _context.Budgets.RemoveRange(user.Budgets);
            _context.Reminders.RemoveRange(user.Reminders);

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
