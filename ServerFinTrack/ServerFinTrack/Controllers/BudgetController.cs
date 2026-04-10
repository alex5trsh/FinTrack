using FinTrackLibrary.DTO.Budget;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly BudgetService _budgetService;

        public BudgetController(ServerFinTrackContext context)
        {
            _context = context;
            _budgetService = new BudgetService(_context);
        }

        [HttpGet("{familyId}/initial")]
        public async Task<ActionResult<BudgetDTO>> Get(int familyId)
        {
            var results = await _budgetService.GetAsync(familyId);

            if (results.Count == 0)
                return BadRequest("У пользователя нет бюджетов");

            return Ok(results);
        }


        [HttpGet("{familyId}")]
        public async Task<ActionResult<BudgetPullDTO>> Get(int familyId, DateTime lastSync)
        {
            var results = await _budgetService.GetAsync(familyId, lastSync);

            if (results == null)
                return BadRequest("У пользователя нет бюджетов");

            return Ok(results);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BudgetDTO budget)
        {
            var result = await _budgetService.CreateAsync(budget);

            if (result == null)
                return BadRequest("Такой бюджет уже существует.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, BudgetDTO budget)
        {
            var result = await _budgetService.UpdateAsync(id, budget);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _budgetService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
