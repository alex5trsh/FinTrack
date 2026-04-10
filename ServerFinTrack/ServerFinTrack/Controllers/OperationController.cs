using FinTrackLibrary.DTO.Operation;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly OperationService _operationService;

        public OperationController(ServerFinTrackContext context)
        {
            _context = context;
            _operationService = new OperationService(_context);
        }

        [HttpGet("{familyId}/initial")]
        public async Task<ActionResult<OperationDTO>> Get(int familyId)
        {
            var results = await _operationService.GetAsync(familyId);

            if (results.Count == 0)
                return BadRequest("У пользователя нет операций");

            return Ok(results);
        }


        [HttpGet("{familyId}")]
        public async Task<ActionResult<OperationPullDTO>> Get(int familyId, DateTime lastSync)
        {
            var results = await _operationService.GetAsync(familyId, lastSync);

            if (results == null)
                return BadRequest("У пользователя нет операций");

            return Ok(results);
        }

        [HttpPost]
        public async Task<IActionResult> Create(OperationDTO operation)
        {
            var result = await _operationService.CreateAsync(operation);

            if (result == null)
                return BadRequest("Такая операция уже существует.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OperationDTO operation)
        {
            var result = await _operationService.UpdateAsync(id, operation);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _operationService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
