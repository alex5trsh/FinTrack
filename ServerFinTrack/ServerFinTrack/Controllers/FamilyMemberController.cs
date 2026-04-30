using FinTrackLibrary.DTO.Family;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;
using ServerFinTrack.Services.Confirmation;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamilyMemberController: Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly FamilyMemberService _familyMemberService;

        public FamilyMemberController(ServerFinTrackContext context, EmailService emailService)
        {
            _context = context;
            _familyMemberService = new FamilyMemberService(_context, emailService);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FamilyMemberDTO familyMember)
        {
            var result = await _familyMemberService.UpdateAsync(id, familyMember);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPost("invite")]
        public async Task<IActionResult> InviteToFamily(int familyId, string email)
        {
            var result = await _familyMemberService.InviteToFamily(familyId, email);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPost("confirm-invitation")]
        public async Task<IActionResult> ConfirmInvitation(string code)
        {
            var result = await _familyMemberService.ConfirmInvitation(code);

            if (!result)
                return BadRequest();

            return Ok();
        }

        [HttpPost("leave-family")]
        public async Task<IActionResult> LeaveFamily(int userId)
        {
            var result = await _familyMemberService.LeaveFamily(userId);

            if (!result)
                return BadRequest();

            return Ok();
        }

        [HttpDelete("remove-from-family")]
        public async Task<IActionResult> RemoveFromFamily(int removeUserId, int adminUserId)
        {
            var result = await _familyMemberService.RemoveFromFamily(removeUserId, adminUserId);

            if (!result)
                return BadRequest();

            return Ok();
        }
    }
}
