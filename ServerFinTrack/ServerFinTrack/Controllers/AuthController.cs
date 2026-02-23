using Azure.Core;
using FinTrackLibrary.DTO;
using FinTrackLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;
using System.Text;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly ServerFinTrackContext _context;

        public AuthController(ServerFinTrackContext context)
        {
            _context = context;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(AuthRequest request)
        {
            var existingUser= await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name && u.Surname == request.Surname);
            if (existingUser != null) 
            {
                return BadRequest("Пользователь уже существует");
            }
            var passwordHash = PasswordHelper.HashPassword(request.Password);
            var user = new User(request.Name, request.Surname, passwordHash);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new AuthResponse { Id = user.Id, DateOfRegistration = DateTime.Now });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name && u.Surname == request.Surname);
            if (user == null)
            {
                return BadRequest("Пользователь не найден");
            }

            if(!PasswordHelper.VerifyPassword(request.Password, user.Password))
            {
                return BadRequest("Неверный пароль");
            }           

            return Ok(new AuthResponse { Id = user.Id, DateOfRegistration = user.DateOfRegistration});
        }

    }
}
