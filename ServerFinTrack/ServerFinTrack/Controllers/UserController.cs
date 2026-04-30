using FinTrackLibrary.DTO.Email;
using FinTrackLibrary.DTO.User;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("resend")]
        public async Task<IActionResult> Resend([FromBody] EmailConfirmationDTO dto)
        {
            var result = await _userService.SendConfirmationAsync(dto);

            if (!result)
            {
                return BadRequest("Ошибка при отправке.");
            }

            return Ok();
        }

        [HttpPost("change-email")]
        public async Task<IActionResult> ChangeEmail(EmailConfirmationDTO dto)
        {
            var result = await _userService.ChangeEmailAsync(dto);

            if (result == null)
            {
                return BadRequest("Ошибка при смене почты.");
            }

            return Ok(result);
        }

        [HttpGet("confirm-email/{code}")]
        public async Task<IActionResult> ConfirmEmail(string code)
        {
            var result = await _userService.ConfirmEmailAsync(code);

            if (result == null)
                return BadRequest("Ошибка подтверждения");

            return Ok(result);
        }


        [HttpGet("{email}/check-email")]
        public async Task<IActionResult> CheckEmail(string email)
        {
            var result = await _userService.CheckEmailAsync(email);

            if (!result)
                return BadRequest();

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UserDTO user)
        {
            var result = await _userService.UpdateAsync(user);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
