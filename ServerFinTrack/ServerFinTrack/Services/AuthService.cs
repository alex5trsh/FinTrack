using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using FinTrackLibrary.Services;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class AuthService
    {
        private readonly ServerFinTrackContext _context;

        private readonly EmailService _emailService;

        public AuthService(ServerFinTrackContext context, EmailService emailService)
        {
            _emailService = emailService;
            _context = context;
        }

        public async Task<AuthResponse> RegisterAsync(AuthRequest request)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name 
                && u.Email == request.Email
                && !u.IsDeleted);

            if (existingUser != null)
            {
                return null;
            }
            var passwordHash = PasswordHelper.HashPassword(request.Password);
            var user = new User(request.Name, request.Email, passwordHash);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await SendConfirmationAsync(new EmailConfirmationDTO { UserId = user.Id, Email = user.Email});

            return new AuthResponse 
            { 
                Id = user.Id, 
                DateOfRegistration = DateTime.UtcNow };
        }

        public async Task<bool> ChangeEmailAsync(EmailConfirmationDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.UserId 
                && !x.IsDeleted);

            if (user == null)
                return false;

            user.Email = dto.Email;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await SendConfirmationAsync(new EmailConfirmationDTO { UserId = user.Id, Email = user.Email });

            return true;
        }

        public async Task<bool> SendConfirmationAsync(EmailConfirmationDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.UserId 
                && x.Email == dto.Email 
                && !x.IsDeleted);

            if (user == null)
                return false;

            var oldTokens = _context.EmailConfirmations
                .Where(x => x.UserId == user.Id && !x.IsUsed);

            _context.EmailConfirmations.RemoveRange(oldTokens);

            var token = TokenHelper.GenerateToken();
            var tokenHash = TokenHelper.HashToken(token);

            var confirmation = new EmailConfirmation
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30),
                IsUsed = false
            };

            _context.EmailConfirmations.Add(confirmation);
            await _context.SaveChangesAsync();

            var link = $"https://your-api.com/api/auth/confirm-email?token={Uri.EscapeDataString(token)}";

            await _emailService.SendAsync(
                user.Email,
                "Подтверждение почты",
                $"Чтобы завершить регистрацию, подтвердите почту по ссылке:\n{link}\n" +
                $"Если это были не вы — просто проигнорируйте письмо."
            );

            return true;
        }


        public async Task<bool> ConfirmEmailAsync(string token)
        {
            var tokenHash = TokenHelper.HashToken(token);

            var confirmation = await _context.EmailConfirmations
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);

            if (confirmation == null || confirmation.IsUsed || confirmation.ExpiresAt < DateTime.UtcNow)
                    return false;

            var user = await _context.Users.FindAsync(confirmation.UserId);

            if(user == null) 
                return false;

            user.IsEmailConfirmed = true;
            confirmation.IsUsed = true;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckConfirmationAsync(EmailConfirmationDTO dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);

            if (user == null)
                return false;

            return user.IsEmailConfirmed;
        }

        public async Task<AuthResponse> LoginAsync(AuthRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name 
                && u.Email == request.Email
                && !u.IsDeleted);

            if (user == null)
            {
                return null;
            }

            if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            {
                return null;
            }

            return new AuthResponse 
            { 
                Id = user.Id, 
                DateOfRegistration = user.DateOfRegistration 
            };
        }
    }
}
