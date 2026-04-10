using FinTrackLibrary.DTO.Account;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly AccountService _accountService;

        public AccountController(ServerFinTrackContext context)
        {
            _context = context;
            _accountService = new AccountService(_context);
        }

        [HttpGet("{familyMemberId}/initial")]
        public async Task<ActionResult<AccountDTO>> Get(int familyId)
        {
            var results = await _accountService.GetAsync(familyId);

            if (results.Count == 0)
                return BadRequest("У пользователя нет счетов");

            return Ok(results);
        }


        [HttpGet("{familyId}")]
        public async Task<ActionResult<AccountPullDTO>> Get(int familyId, DateTime lastSync)
        {
            var results = await _accountService.GetAsync(familyId, lastSync);

            if (results == null)
                return BadRequest("У пользователя нет счетов");

            return Ok(results);
        }


        [HttpPost]
        public async Task<IActionResult> Create(AccountDTO account)
        {
            var result = await _accountService.CreateAsync(account);

            if (result == null)
                return BadRequest("Такой счет уже существует.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AccountDTO account)
        {
            var result = await _accountService.UpdateAsync(id, account);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _accountService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }

}
