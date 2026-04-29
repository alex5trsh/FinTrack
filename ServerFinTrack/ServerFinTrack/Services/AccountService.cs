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

        public async Task<List<AccountDTO>> GetAsync(int familyId)
        {
            return await _context.Accounts.Where(a => a.FamilyMember.FamilyId == familyId
            && !a.IsDeleted)
                .Select(a => new AccountDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    Name = a.Name,
                    Type = a.Type,
                    CurrentBalance = a.CurrentBalance,
                    IsActive = a.IsActive,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }
    
        public async Task<AccountPullDTO> GetAsync(int familyId, DateTime lastSync)
        {
            var accounts = new AccountPullDTO();
            accounts.UpdatedAccounts = await _context.Accounts.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new AccountDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    Name = a.Name,
                    Type = a.Type,
                    CurrentBalance = a.CurrentBalance,
                    IsActive = a.IsActive,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            accounts.DeletedAccountIds = await _context.Accounts.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return accounts;
        }

        public async Task<AccountDTO> CreateAsync(AccountDTO dto)
        {
            if (!await IsAccountUniqueAsync(dto.ServerFamilyMemberId, dto.Name, dto.Type,
                dto.CurrentBalance, dto.IsActive))
            {
                return null;
            }

            var account = new Account(dto.ServerFamilyMemberId, dto.Name, dto.Type,
                dto.CurrentBalance, dto.IsActive, dto.CreatedAt, DateTime.UtcNow);
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return new AccountDTO
            {
                ServerId = account.Id,
                ServerFamilyMemberId = account.FamilyMemberId,
                Name = account.Name,
                Type = account.Type,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt,
            };
        }

        public async Task<DateTime?> UpdateAsync(AccountDTO dto)
        {
            if(dto.ServerId == null)
            {
                return null;
            }

            var account = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == dto.ServerId.Value
                && !x.IsDeleted);

            if (account == null)
                return null;

            account.Name = dto.Name;
            account.Type = dto.Type;
            account.CurrentBalance = dto.CurrentBalance;
            account.IsActive = dto.IsActive;
            account.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return account.UpdatedAt;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id 
            && !a.IsDeleted);

            if (account == null)
                return false;

            var hasOperations = await _context.Operations.AnyAsync(o => o.AccountToId == id || o.AccountFromId == id);

            if (hasOperations)
                return false;

            var now = DateTime.UtcNow;
            account.DeleteAccount();

            var budgets = await _context.Budgets.Where(a => a.AccountId == id
               && !a.IsDeleted).ToListAsync();

            foreach ( var budget in budgets )
            {
                budget.DeleteBudget();
            }

            var reminders = await _context.Reminders.Where(a => a.AccountId == id
               && !a.IsDeleted).ToListAsync();

            foreach (var reminder in reminders)
            {
                reminder.DeleteReminder();
            }

            var financialGoal = await _context.FinancialGoals.FirstOrDefaultAsync(a => a.AccountId == id
               && !a.IsDeleted);

            if(financialGoal != null )
            {
                financialGoal.DeleteFinancialGoal();
            }
;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsAccountUniqueAsync(int familyMemberId, string name, TypeAccount type,
            decimal currentBalance, bool isActive)
        {
            return !await _context.Accounts.AnyAsync(c =>
                c.FamilyMemberId == familyMemberId 
                && c.Name == name
                && c.Type == type 
                && c.CurrentBalance == currentBalance
                && c.IsActive == isActive);
        }
    }

}
