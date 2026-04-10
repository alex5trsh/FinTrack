using FinTrackLibrary.DTO.FinancialGoal;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class FinancialGoalService
    {
        private readonly ServerFinTrackContext _context;

        public FinancialGoalService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<List<FinancialGoalDTO>> GetAsync(int familyId)
        {
            return await _context.FinancialGoals.Where(a => a.FamilyMember.FamilyId == familyId
                && !a.IsDeleted)
                .Select(a => new FinancialGoalDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerFamilyId = a.FamilyMember.FamilyId,
                    ServerAccountId = a.AccountId,
                    Name = a.Name,
                    DateOfStart = a.DateOfStart,
                    DateOfEnd = a.DateOfEnd,
                    Sum = a.Sum,
                    Status = a.Status,
                    Description = a.Description
                })
                .ToListAsync();
        }

        public async Task<FinancialGoalPullDTO> GetAsync(int familyId, DateTime lastSync)
        {
            var financialGoals = new FinancialGoalPullDTO();
            financialGoals.UpdatedFinancialGoals = await _context.FinancialGoals.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new FinancialGoalDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerFamilyId = a.FamilyMember.FamilyId,
                    ServerAccountId = a.AccountId,
                    Name = a.Name,
                    DateOfStart = a.DateOfStart,
                    DateOfEnd = a.DateOfEnd,
                    Sum = a.Sum,
                    Status = a.Status,
                    Description = a.Description,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            financialGoals.DeletedFinancialGoalIds = await _context.FinancialGoals.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return financialGoals;
        }

        public async Task<FinancialGoalDTO> CreateAsync(FinancialGoalDTO dto)
        {
            if (!await IsFinancialGoalUniqueAsync(dto.ServerFamilyMemberId, dto.ServerAccountId, dto.Name, dto.DateOfStart,
                dto.DateOfEnd, dto.Sum, dto.Status, dto.Description))
            {
                return null;
            }

            var financialGoal = new FinancialGoal(dto.ServerFamilyMemberId, dto.ServerAccountId, dto.Name,
                dto.DateOfStart, dto.DateOfEnd, dto.Sum, dto.Status, dto.Description);
            _context.FinancialGoals.Add(financialGoal);
            await _context.SaveChangesAsync();

            return new FinancialGoalDTO
            {
                ServerId = financialGoal.Id,
                ServerFamilyMemberId = financialGoal.FamilyMemberId,
                ServerFamilyId = financialGoal.FamilyMember.FamilyId,
                ServerAccountId = financialGoal.AccountId,
                Name = financialGoal.Name,
                DateOfStart = financialGoal.DateOfStart,
                DateOfEnd = financialGoal.DateOfEnd,
                Sum = financialGoal.Sum,
                Status = financialGoal.Status,
                Description = financialGoal.Description
            };
        }

        public async Task<bool> UpdateAsync(int id, FinancialGoalDTO dto)
        {
            var financialGoal = await _context.FinancialGoals.FindAsync(id);

            if (financialGoal == null)
                return false;

            financialGoal.AccountId = dto.ServerAccountId;
            financialGoal.Name = dto.Name;
            financialGoal.DateOfStart = dto.DateOfStart;
            financialGoal.DateOfEnd = dto.DateOfEnd;
            financialGoal.Sum = dto.Sum;
            financialGoal.Status = dto.Status;
            financialGoal.Description = dto.Description;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var financialGoal = await _context.FinancialGoals.FindAsync(id);

            if (financialGoal == null)
                return false;

            _context.FinancialGoals.Remove(financialGoal);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsFinancialGoalUniqueAsync(int familyMemberId, int accountId, string name, DateTime dateOfStart,
            DateTime dateOfEnd, decimal sum, Status status, string? description)
        {
            return !await _context.FinancialGoals.AnyAsync(c =>
                c.FamilyMemberId == familyMemberId
                && c.AccountId == accountId
                && c.Name == name
                && c.DateOfStart == dateOfStart
                && c.DateOfEnd == dateOfEnd
                && c.Sum == sum
                && c.Status == status
                && c.Description == description);
        }
    }
}
