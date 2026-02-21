using Azure.Core;
using FinTrackLibrary.DTO;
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
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var existingUser= await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Name && u.Surname == request.Surname);
            if (existingUser != null) 
            {
                return BadRequest("Пользователь уже существует");
            }
            var passwordHash = HashPassword(request.Password);
            var user = new User(request.Name, request.Surname, passwordHash);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok();
        }

        private string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
