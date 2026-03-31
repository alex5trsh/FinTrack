using FinTrackLibrary.DTO.User;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {

        private readonly ServerFinTrackContext _context;

        private readonly UserService _userService;

        public UserController(ServerFinTrackContext context)
        {
            _context = context;
            _userService = new UserService(_context);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserDTO account)
        {
            var result = await _userService.UpdateAsync(id, account);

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
