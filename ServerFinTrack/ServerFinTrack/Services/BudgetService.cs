using FinTrackLibrary.DTO.Budget;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class BudgetService
    {
        private readonly ServerFinTrackContext _context;

        public BudgetService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<List<BudgetDTO>> GetAsync(int familyId)
        {
            return await _context.Budgets.Where(a => a.FamilyMember.FamilyId == familyId
                && !a.IsDeleted)
                .Select(a => new BudgetDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerCategoryId = a.CategoryId,    
                    ServerAccountId = a.AccountId,
                    StartOfPeriod = a.StartOfPeriod,
                    EndOfPeriod = a.EndOfPeriod,
                    LimitAmount = a.LimitAmount,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<BudgetPullDTO> GetAsync(int familyId, DateTime lastSync)
        {
            var budgets = new BudgetPullDTO();
            budgets.UpdatedBudgets = await _context.Budgets.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new BudgetDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerCategoryId = a.CategoryId,
                    ServerAccountId = a.AccountId,
                    StartOfPeriod = a.StartOfPeriod,
                    EndOfPeriod = a.EndOfPeriod,
                    LimitAmount = a.LimitAmount,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            budgets.DeletedBudgetIds = await _context.Budgets.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return budgets;
        }

        public async Task<BudgetDTO> CreateAsync(BudgetDTO dto)
        {
            if (!await IsBudgetUniqueAsync(dto.ServerFamilyMemberId, dto.ServerCategoryId, dto.ServerAccountId, dto.StartOfPeriod,
                dto.EndOfPeriod, dto.LimitAmount))
            {
                return null;
            }

            var budget = new Budget(dto.ServerFamilyMemberId, dto.ServerCategoryId, dto.ServerAccountId, dto.StartOfPeriod,
                dto.EndOfPeriod, dto.LimitAmount,dto.CreatedAt, DateTime.UtcNow);
            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync();

            return new BudgetDTO
            {
                ServerId = budget.Id,
                ServerFamilyMemberId = budget.FamilyMemberId,
                ServerCategoryId = budget.CategoryId,
                ServerAccountId = budget.AccountId,
                StartOfPeriod = budget.StartOfPeriod,
                EndOfPeriod = budget.EndOfPeriod,
                LimitAmount = budget.LimitAmount,
                CreatedAt = budget.CreatedAt,
                UpdatedAt = budget.UpdatedAt,
            };
        }

        public async Task<DateTime?> UpdateAsync(BudgetDTO dto)
        {
            if (dto.ServerId == null)
            {
                return null;
            }

            var budget = await _context.Budgets.FirstOrDefaultAsync(x => x.Id == dto.ServerId.Value
                && !x.IsDeleted);

            if (budget == null)
                return null;

            budget.CategoryId = dto.ServerCategoryId;
            budget.AccountId = dto.ServerAccountId;
            budget.StartOfPeriod = dto.StartOfPeriod;
            budget.EndOfPeriod = dto.EndOfPeriod;
            budget.LimitAmount = dto.LimitAmount;
            budget.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return budget.UpdatedAt;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var budget = await _context.Budgets.FirstOrDefaultAsync(a => a.Id == id
            && !a.IsDeleted);

            if (budget == null)
                return false;

            budget.DeleteBudget();

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsBudgetUniqueAsync(int familyMemberId, int? categoryId, int? accountId,
            DateTime startOfPeriod, DateTime endOfPeriod, decimal limitAmount)
        {
            return !await _context.Budgets.AnyAsync(c =>
                c.FamilyMemberId == familyMemberId 
                && c.CategoryId == categoryId
                && c.AccountId == accountId
                && c.StartOfPeriod == startOfPeriod
                && c.EndOfPeriod == endOfPeriod
                && c.LimitAmount == limitAmount);
        }
    }
}
