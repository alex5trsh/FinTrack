using FinTrackLibrary.DTO.Operation;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using Operation = ServerFinTrack.Models.Operation;

namespace ServerFinTrack.Services
{
    public class OperationService
    {
        private readonly ServerFinTrackContext _context;

        private readonly TransactionService _transactionService;

        public OperationService(ServerFinTrackContext context)
        {
            _context = context;
            _transactionService = new TransactionService(_context);
        }

        public async Task<List<OperationDTO>> GetAsync(int familyId)
        {
            return await _context.Operations.Where(a => a.FamilyMember.FamilyId == familyId
                && !a.IsDeleted)
                .Select(a => new OperationDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerFamilyId = a.FamilyMember.FamilyId,
                    Date = a.Date,
                    Type = a.Type,
                    ServerCategoryId = a.CategoryId,
                    Sum = a.Sum,
                    ServerAccountFromId = a.AccountFromId,
                    ServerAccountToId = a.AccountToId,
                    Description = a.Description
                })
                .ToListAsync();
        }

        public async Task<OperationPullDTO> GetAsync(int familyId, DateTime lastSync)
        {
            var operations = new OperationPullDTO();
            operations.UpdatedOperations = await _context.Operations.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new OperationDTO
                {
                    ServerId = a.Id,
                    ServerFamilyMemberId = a.FamilyMemberId,
                    ServerFamilyId = a.FamilyMember.FamilyId,
                    Date = a.Date,
                    Type = a.Type,
                    ServerCategoryId = a.CategoryId,
                    Sum = a.Sum,
                    ServerAccountFromId = a.AccountFromId,
                    ServerAccountToId = a.AccountToId,
                    Description = a.Description,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            operations.DeletedOperationIds = await _context.Operations.Where(a => a.FamilyMember.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return operations;
        }

        public async Task<OperationDTO> CreateAsync(OperationDTO dto)
        {
            if (!await IsOperationUniqueAsync(dto.ServerFamilyMemberId, dto.Date, dto.Type, dto.ServerCategoryId, dto.Sum,
                dto.ServerAccountFromId, dto.ServerAccountToId, dto.Description))
            {
                return null;
            }

            var operation = new Operation {
                FamilyMemberId = dto.ServerFamilyMemberId,
                Date = dto.Date, 
                Type = dto.Type, 
                CategoryId = dto.ServerCategoryId, 
                Sum = dto.Sum,
                AccountFromId = dto.ServerAccountFromId, 
                AccountToId = dto.ServerAccountToId, 
                Description = dto.Description 
            };

            var success = await _transactionService.AddOperationAsync(operation);
            if(!success)
            {
                return null;
            }

            return new OperationDTO
            {
                ServerId = operation.Id,
                ServerFamilyMemberId = operation.FamilyMemberId,
                ServerFamilyId = operation.FamilyMember.FamilyId,
                Date = operation.Date,
                Type = operation.Type,
                ServerCategoryId = operation.CategoryId,
                Sum = operation.Sum,
                ServerAccountFromId = operation.AccountFromId,
                ServerAccountToId = operation.AccountToId,
                Description = operation.Description
            };
        }

        public async Task<bool> UpdateAsync(int id, OperationDTO dto)
        {
            var operation = await _context.Operations.FindAsync(id);

            if (operation == null)
                return false;

            var updatedOperation = new Operation
            {
                FamilyMemberId = dto.ServerFamilyMemberId,
                Date = dto.Date,
                Type = dto.Type,
                CategoryId = dto.ServerCategoryId,
                Sum = dto.Sum,
                AccountFromId = dto.ServerAccountFromId,
                AccountToId = dto.ServerAccountToId,
                Description = dto.Description
            };

            var success = await _transactionService.UpdateOperationAsync(operation, updatedOperation);

            return success;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var operation = await _context.Operations.FindAsync(id);

            if (operation == null)
                return false;

            var success = await _transactionService.DeleteOperationAsync(operation);

            return success;
        }

        public async Task<bool> IsOperationUniqueAsync(int familyMemberId, DateTime date, TypeOperation type, int? categoryId, decimal sum,
                int? accountFromId, int? accountToId, string? description)
        {
            return !await _context.Operations.AnyAsync(c =>
                c.FamilyMemberId == familyMemberId
                && c.Date == date
                && c.Type == type
                && c.CategoryId == categoryId
                && c.Sum == sum
                && c.AccountFromId == accountFromId
                && c.AccountToId == accountToId
                && c.Description == description);
        }
    }
}
