using FinTrackLibrary.DTO.Family;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamilyController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly FamilyService _familyService;

        public FamilyController(ServerFinTrackContext context)
        {
            _context = context;
            _familyService = new FamilyService(_context);
        }

        [HttpGet("{familyId}/initial")]
        public async Task<ActionResult<FamilyMemberDTO>> Get(int familyId)
        {
            var results = await _familyService.GetAsync(familyId);

            if (results == null)
                return BadRequest();

            return Ok(results);
        }

        [HttpGet("{userId}/context")]
        public async Task<ActionResult<FamilyContextPullDTO>> Get(int userId, int familyId, DateTime lastSync)
        {
            var results = await _familyService.GetContextAsync(userId, familyId, lastSync);

            if (results == null)
                return BadRequest();

            return Ok(results);
        }
    }
}
