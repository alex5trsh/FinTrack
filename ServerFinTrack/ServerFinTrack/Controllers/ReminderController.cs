using FinTrackLibrary.DTO.Reminder;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReminderController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly ReminderService _reminderService;

        public ReminderController(ServerFinTrackContext context)
        {
            _context = context;
            _reminderService = new ReminderService(_context);
        }

        [HttpGet("{userId}/initial")]
        public async Task<ActionResult<ReminderDTO>> Get(int userId)
        {
            var results = await _reminderService.GetAsync(userId);

            if (results.Count == 0)
                return BadRequest("У пользователя нет напоминаний");

            return Ok(results);
        }


        [HttpGet("{userId}")]
        public async Task<ActionResult<ReminderPullDTO>> Get(int userId, DateTime lastSync)
        {
            var results = await _reminderService.GetAsync(userId, lastSync);

            if (results == null)
                return BadRequest("У пользователя нет напоминаний");

            return Ok(results);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReminderDTO reminder)
        {
            var result = await _reminderService.CreateAsync(reminder);

            if (result == null)
                return BadRequest("Такое напоминание уже существует.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ReminderDTO reminder)
        {
            var result = await _reminderService.UpdateAsync(id, reminder);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _reminderService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
