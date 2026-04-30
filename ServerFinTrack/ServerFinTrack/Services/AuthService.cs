using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using FinTrackLibrary.DTO.Family;
using FinTrackLibrary.Services;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;
using ServerFinTrack.Services.Confirmation;

namespace ServerFinTrack.Services
{
    public class AuthService
    {
        private readonly ServerFinTrackContext _context;

        private readonly NotificationService _notificationService;

        public AuthService(ServerFinTrackContext context, EmailService emailService)
        {
            _context = context;
            var confirmationService = new ConfirmationService(_context);
            _notificationService = new NotificationService(confirmationService, emailService);           
        }

        public async Task<AuthResponse> RegisterAsync(AuthRequest request)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email
                && !u.IsDeleted);

            User user;

            if (existingUser != null && existingUser.IsEmailConfirmed)
            {
                if(existingUser.IsEmailConfirmed)
                    return null;

                user = existingUser;
            }
            else
            {
                var passwordHash = PasswordHelper.HashPassword(request.Password);
                user = new User(request.Name, request.Email, passwordHash);
                user.UpdatedAt = user.CreatedAt;
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            var familyMember = await _context.FamilyMembers
                .Include(f => f.Family)
                .FirstOrDefaultAsync(f => f.UserId == user.Id);

            Family family;

            if (familyMember == null)
            {
                
                    family = new Family
                    {
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.Families.Add(family);
                    await _context.SaveChangesAsync();
                try
                {
                    familyMember = new FamilyMember
                    {
                        UserId = user.Id,
                        FamilyId = family.Id,
                        IsAdmin = true,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.FamilyMembers.Add(familyMember);
                    await _context.SaveChangesAsync();
                }
                catch(Exception ex)
                {

                }
            }
            else
            {
                family = familyMember.Family;
            }

            try
            {
                await _notificationService.SendEmailConfirmationAsync(user.Id, user.Email);
            }
            catch
            {

            }

            return new AuthResponse
            {
                Id = user.Id,  
                Name = user.Name,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsEmailConfirmed = user.IsEmailConfirmed,
                Family = new FamilyDTO { 
                    ServerId = family.Id, 
                    CreatedAt = family.CreatedAt
                },
                FamilyMember = new FamilyMemberDTO
                {
                    ServerId = familyMember.Id,
                    ServerUserId = familyMember.UserId,
                    ServerFamilyId = familyMember.FamilyId,
                    IsAdmin = familyMember.IsAdmin,
                    CreatedAt = familyMember.CreatedAt,
                    UpdatedAt = familyMember.UpdatedAt
                }
            };
        }

        

        public async Task<AuthResponse> LoginAsync(AuthRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email
                && !u.IsDeleted);

            if (user == null)
            {
                return null;
            }

            if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            {
                return null;
            }

            var familyMember = await _context.FamilyMembers.FirstOrDefaultAsync(u => u.UserId == user.Id
                && !u.IsDeleted);

            if (familyMember == null)
            {
                return null;
            }

            var family = await _context.Families.FirstOrDefaultAsync(u => u.Id == familyMember.FamilyId
                && !u.IsDeleted);

            if (family == null)
            {
                return null;
            }

            return new AuthResponse 
            { 
                Id = user.Id, 
                Name = user.Name,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsEmailConfirmed = user.IsEmailConfirmed,
                Family = new FamilyDTO
                {
                    ServerId = family.Id,
                    CreatedAt = family.CreatedAt
                },
                FamilyMember = new FamilyMemberDTO
                {
                    ServerId = familyMember.Id,
                    ServerUserId = familyMember.UserId,
                    ServerFamilyId = familyMember.FamilyId,
                    IsAdmin = familyMember.IsAdmin,
                    CreatedAt = familyMember.CreatedAt,
                    UpdatedAt = familyMember.UpdatedAt
                }
            };
        }
    }
}
