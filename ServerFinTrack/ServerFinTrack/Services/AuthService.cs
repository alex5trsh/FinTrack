using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using FinTrackLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class AuthService
    {
        private readonly ServerFinTrackContext _context;

        public AuthService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<AuthResponse> RegisterAsync(AuthRequest request)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name 
                && u.Surname == request.Surname);
            if (existingUser != null)
            {
                return null;
            }
            var passwordHash = PasswordHelper.HashPassword(request.Password);
            var user = new User(request.Name, request.Surname, passwordHash);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponse 
            { 
                Id = user.Id, 
                DateOfRegistration = DateTime.Now }
            ;
        }

        public async Task<AuthResponse> LoginAsync(AuthRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name 
                && u.Surname == request.Surname);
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
