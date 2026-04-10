using FinTrackLibrary.DTO.Category;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;
using System.Threading.Tasks;

namespace ServerFinTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        private readonly ServerFinTrackContext _context;

        private readonly CategoryService _categoryService;        

        public CategoryController(ServerFinTrackContext context)
        {
            _context = context;
            _categoryService = new CategoryService(_context);
        }

        [HttpGet("{familyId}/initial")]
        public async Task<ActionResult<CategoryDTO>> Get(int familyId)
        {
            var results = await _categoryService.GetAsync(familyId);

            if (results.Count == 0)
                return BadRequest("У пользователя нет категорий");

            return Ok(results);
        }


        [HttpGet("{familyId}")]
        public async Task<ActionResult<CategoryPullDTO>> Get(int familyId, DateTime lastSync)
        {
            var results = await _categoryService.GetAsync(familyId, lastSync);

            if (results == null)
                return BadRequest("У пользователя нет категорий");

            return Ok(results);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTO category)
        {
            var result = await _categoryService.CreateAsync(category);

            if (result == null)
                return BadRequest("Такая категория уже существует.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryDTO category)
        {
            var result = await _categoryService.UpdateAsync(id, category);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
