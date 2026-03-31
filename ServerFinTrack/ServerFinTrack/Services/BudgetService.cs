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

        public async Task<List<BudgetDTO>> GetAsync(int userId)
        {
            return await _context.Budgets.Where(a => a.UserId == userId
                && !a.IsDeleted)
                .Select(a => new BudgetDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    ServerCategoryId = a.CategoryId,    
                    ServerAccountId = a.AccountId,
                    StartOfPeriod = a.StartOfPeriod,
                    EndOfPeriod = a.EndOfPeriod,
                    LimitAmount = a.LimitAmount
                })
                .ToListAsync();
        }

        public async Task<BudgetPullDTO> GetAsync(int userId, DateTime lastSync)
        {
            var budgets = new BudgetPullDTO();
            budgets.UpdatedBudgets = await _context.Budgets.Where(a => a.UserId == userId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new BudgetDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    ServerCategoryId = a.CategoryId,
                    ServerAccountId = a.AccountId,
                    StartOfPeriod = a.StartOfPeriod,
                    EndOfPeriod = a.EndOfPeriod,
                    LimitAmount = a.LimitAmount,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            budgets.DeletedBudgetIds = await _context.Budgets.Where(a => a.UserId == userId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return budgets;
        }

        public async Task<BudgetDTO> CreateAsync(BudgetDTO dto)
        {
            if (!await IsBudgetUniqueAsync(dto.ServerUserId, dto.ServerCategoryId, dto.ServerAccountId, dto.StartOfPeriod,
                dto.EndOfPeriod, dto.LimitAmount))
            {
                return null;
            }

            var budget = new Budget(dto.ServerUserId, dto.ServerCategoryId, dto.ServerAccountId, dto.StartOfPeriod,
                dto.EndOfPeriod, dto.LimitAmount);
            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync();

            return new BudgetDTO
            {
                ServerId = budget.Id,
                ServerUserId = budget.UserId,
                ServerCategoryId = budget.CategoryId,
                ServerAccountId = budget.AccountId,
                StartOfPeriod = budget.StartOfPeriod,
                EndOfPeriod = budget.EndOfPeriod,
                LimitAmount = budget.LimitAmount
            };
        }

        public async Task<bool> UpdateAsync(int id, BudgetDTO dto)
        {
            var budget = await _context.Budgets.FindAsync(id);

            if (budget == null)
                return false;

            budget.CategoryId = dto.ServerCategoryId;
            budget.AccountId = dto.ServerAccountId;
            budget.StartOfPeriod = dto.StartOfPeriod;
            budget.EndOfPeriod = dto.EndOfPeriod;
            budget.LimitAmount = dto.LimitAmount;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var budget = await _context.Budgets.FindAsync(id);

            if (budget == null)
                return false;

            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsBudgetUniqueAsync(int userId, int? categoryId, int? accountId,
            DateTime startOfPeriod, DateTime endOfPeriod, decimal limitAmount)
        {
            return !await _context.Budgets.AnyAsync(c =>
                c.UserId == userId 
                && c.CategoryId == categoryId
                && c.AccountId == accountId
                && c.StartOfPeriod == startOfPeriod
                && c.EndOfPeriod == endOfPeriod
                && c.LimitAmount == limitAmount);
        }
    }
}
