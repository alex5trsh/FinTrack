using FinTrackLibrary.DTO;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinancialGoalController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly FinancialGoalService _financialGoalService;

        public FinancialGoalController(ServerFinTrackContext context)
        {
            _context = context;
            _financialGoalService = new FinancialGoalService(_context);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FinancialGoalDTO financialGoal)
        {
            var result = await _financialGoalService.CreateAsync(financialGoal);

            if (result == null)
                return BadRequest("Такая финансовая цель уже существует.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FinancialGoalDTO financialGoal)
        {
            var result = await _financialGoalService.UpdateAsync(id, financialGoal);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _financialGoalService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
