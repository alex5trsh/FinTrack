using Azure.Core;
using FinTrackLibrary.DTO;
using FinTrackLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;
using ServerFinTrack.Services;
using System.Text;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly AuthService _authService;

        public AuthController(ServerFinTrackContext context)
        {
            _context = context;
            _authService = new AuthService(_context);
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(AuthRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            if (result == null)
            {
                return BadRequest("Ошибка при регистрации.");
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthRequest request)
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return BadRequest("Ошибка при входе.");
            }

            return Ok(result);
        }

    }
}
