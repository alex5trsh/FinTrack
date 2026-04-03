using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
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

        [HttpPost("resend")]
        public async Task<IActionResult> Resend([FromBody] EmailConfirmationDTO dto)
        {
            var result = await _authService.SendConfirmationAsync(dto);

            if (!result)
            {
                return BadRequest("Ошибка при отправке.");
            }

            return Ok();
        }

        [HttpPost("change-email")]
        public async Task<IActionResult> ChangeEmail(EmailConfirmationDTO dto)
        {
            var result = await _authService.ChangeEmailAsync(dto);

            if (result == null)
            {
                return BadRequest("Ошибка при смена почты.");
            }

            return Ok(result);
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            var result = await _authService.ConfirmEmailAsync(token);

            if (!result)
                return BadRequest("Ошибка подтверждения");

            return Ok();
        }

        [HttpGet("{userId}/check-confirmation")]
        public async Task<IActionResult> CheckConfirmation(int userId)
        {
            var result = await _authService.CheckConfirmationAsync(userId);

            if (result == null)
                return BadRequest("Ошибка подтверждения");

            return Ok(result);
        }

        [HttpGet("{email}/check-email")]
        public async Task<IActionResult> CheckConfirmation(string email)
        {
            var result = await _authService.CheckEmailAsync(email);

            if (!result)
                return BadRequest();

            return Ok();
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
