using FinTrackLibrary.DTO.Account;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class AccountService
    {
        private readonly ServerFinTrackContext _context;

        public AccountService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<List<AccountDTO>> GetAsync(int userId)
        {
            return await _context.Accounts.Where(a => a.UserId == userId
            && !a.IsDeleted)
                .Select(a => new AccountDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    Name = a.Name,
                    Type = a.Type,
                    CurrentBalance = a.CurrentBalance,
                    IsActive = a.IsActive,
                })
                .ToListAsync();
        }

        public async Task<AccountPullDTO> GetAsync(int userId, DateTime lastSync)
        {
            var accounts = new AccountPullDTO();
            accounts.UpdatedAccounts = await _context.Accounts.Where(a => a.UserId == userId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new AccountDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    Name = a.Name,
                    Type = a.Type,
                    CurrentBalance = a.CurrentBalance,
                    IsActive = a.IsActive,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            accounts.DeletedAccountIds = await _context.Accounts.Where(a => a.UserId == userId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return accounts;
        }

        public async Task<AccountDTO> CreateAsync(AccountDTO dto)
        {
            if (!await IsAccountUniqueAsync(dto.ServerUserId, dto.Name, dto.Type,
                dto.CurrentBalance, dto.IsActive))
            {
                return null;
            }

            var account = new Account(dto.ServerUserId, dto.Name, dto.Type,
                dto.CurrentBalance, dto.IsActive);
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return new AccountDTO
            {
                ServerId = account.Id,
                ServerUserId = account.UserId,
                Name = account.Name,
                Type = account.Type,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive
            };
        }

        public async Task<bool> UpdateAsync(int id, AccountDTO dto)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
                return false;


            account.Name = dto.Name;
            account.Type = dto.Type;
            account.CurrentBalance = dto.CurrentBalance;
            account.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
                return false;

            var hasOperations = await _context.Operations.AnyAsync(o => o.AccountToId == id || o.AccountFromId == id);

            if (hasOperations)
                return false;

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsAccountUniqueAsync(int userId, string name, TypeAccount type,
            decimal currentBalance, bool isActive)
        {
            return !await _context.Accounts.AnyAsync(c =>
                c.UserId == userId 
                && c.Name == name
                && c.Type == type 
                && c.CurrentBalance == currentBalance
                && c.IsActive == isActive);
        }
    }

}
