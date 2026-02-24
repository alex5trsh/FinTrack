using FinTrackLibrary.DTO;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class CategoryService
    {
        private readonly ServerFinTrackContext _context;

        public CategoryService(ServerFinTrackContext context)
        {
            _context = context;
        }

        public async Task<CategoryDTO> CreateAsync(CategoryDTO dto)
        {
            var category = new Category(dto.ServerUserId, dto.ServerParentCategoryId, dto.Name, dto.Type);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDTO
            {
                ServerId = category.Id,
                Name = category.Name,
                ServerParentCategoryId = category.ParentCategoryId,
                Type = category.Type
            };
        }

        public async Task<Category> UpdateAsync(CategoryDTO dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                UserId = dto.ServerUserId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category;
        }

        public async Task<Category> DeleteAsync(CategoryDTO dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                UserId = dto.ServerUserId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category;
        }
    }
}
