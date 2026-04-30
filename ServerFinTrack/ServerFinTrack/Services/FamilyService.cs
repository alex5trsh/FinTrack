using FinTrackLibrary.DTO.Family;
using FinTrackLibrary.DTO.User;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;

namespace ServerFinTrack.Services
{
    public class FamilyService
    {
        private readonly ServerFinTrackContext _context;

        public FamilyService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<List<FamilyMemberDTO>> GetAsync(int familyId)
        {
            var familyMembers = new List<FamilyMemberDTO>();
            familyMembers = await _context.FamilyMembers.Where(a => a.FamilyId == familyId
                && !a.IsDeleted)
                .Select(a => new FamilyMemberDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    ServerFamilyId = a.FamilyId,
                    IsAdmin = a.IsAdmin,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt,
                    User = new UserInfoDTO
                    {
                        ServerId = a.UserId,
                        Name = a.User.Name,
                        Email = a.User.Email,
                        CreatedAt = a.User.CreatedAt,
                        UpdatedAt = a.User.UpdatedAt
                    }
                })
                .ToListAsync();

            return familyMembers;
        }

        public async Task<FamilyContextPullDTO> GetContextAsync(int userId, int familyId, DateTime lastSync)
        {
            var familyContext = new FamilyContextPullDTO();

            familyContext.CurrentFamilyMember = await _context.FamilyMembers.Where(a => a.UserId == userId
            && !a.IsDeleted).Select(a => new FamilyMemberDTO
            {
                ServerId = a.Id,
                ServerUserId = a.UserId,
                ServerFamilyId = a.FamilyId,
                IsAdmin = a.IsAdmin,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                User = new UserInfoDTO()
                {
                    ServerId = a.UserId,
                    Name = a.User.Name,
                    Email = a.User.Email,
                    CreatedAt = a.User.CreatedAt,
                    UpdatedAt = a.User.UpdatedAt
                }
            })
            .FirstOrDefaultAsync();

            if (familyContext.CurrentFamilyMember == null)
                return null;

            if (familyContext.CurrentFamilyMember.ServerFamilyId != familyId)
            {
                familyId = familyContext.CurrentFamilyMember.ServerFamilyId;
                lastSync = DateTime.MinValue;
            }

            familyContext.FamilyDTO = await _context.Families.Where(a => a.Id == familyId
            && !a.IsDeleted).Select(a => new FamilyDTO
            {
                ServerId = a.Id,
                LastSync = DateTime.UtcNow,
                CreatedAt = a.CreatedAt

            })
            .FirstOrDefaultAsync();

            if (familyContext.FamilyDTO == null)
                return null;

            familyContext.UpdatedFamilyMembers = await _context.FamilyMembers.Where(a => a.FamilyId == familyId
                && a.UpdatedAt > lastSync 
                && !a.IsDeleted)
                .Select(a => new FamilyMemberDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    ServerFamilyId = a.FamilyId,
                    IsAdmin = a.IsAdmin,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt,
                    User = new UserInfoDTO() 
                    { 
                        ServerId = a.UserId,
                        Name = a.User.Name,
                        Email = a.User.Email,
                        CreatedAt = a.User.CreatedAt,
                        UpdatedAt = a.User.UpdatedAt
                    }
                })
                .ToListAsync();
            familyContext.DeletedFamilyMemberIds = await _context.FamilyMembers.Where(a => a.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return familyContext;
        }     
    }
}
