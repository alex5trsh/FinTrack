using FinTrackLibrary.DTO;
using Microsoft.AspNetCore.Mvc;
using ServerFinTrack.Data;
using ServerFinTrack.Services;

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

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTO category)
        {
            var result = await _categoryService.CreateAsync(category);
            return Ok(result);
        }

        //[HttpPut("{id}")]
        //public IActionResult Update(int id, Pizza pizza)
        //{
        //    if (id != pizza.Id)
        //        return BadRequest();

        //    var existingPizza = PizzaService.Get(id);
        //    if (existingPizza is null)
        //        return NotFound();

        //    PizzaService.Update(pizza);

        //    return NoContent();
        //}

        //[HttpDelete("{id}")]
        //public IActionResult Delete(int id)
        //{
        //    var pizza = PizzaService.Get(id);

        //    if (pizza is null)
        //        return NotFound();

        //    PizzaService.Delete(id);

        //    return NoContent();
        //}
    }
}
