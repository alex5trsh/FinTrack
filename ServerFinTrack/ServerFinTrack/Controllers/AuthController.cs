using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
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
