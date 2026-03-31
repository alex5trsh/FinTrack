using FinTrackLibrary.DTO.Category;
using FinTrackLibrary.Models.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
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

        public async Task<List<CategoryDTO>> GetAsync(int userId)
        {
            return await _context.Categories.Where(a => a.UserId == userId
                && !a.IsDeleted)
                .Select(a => new CategoryDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    Name = a.Name,
                    ServerParentCategoryId = a.ParentCategoryId,
                    Type = a.Type
                })
                .ToListAsync();
        }

        public async Task<CategoryPullDTO> GetAsync(int userId, DateTime lastSync)
        {
            var categories = new CategoryPullDTO();
            categories.UpdatedCategories = await _context.Categories.Where(a => a.UserId == userId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new CategoryDTO
                {
                    ServerId = a.Id,
                    ServerUserId = a.UserId,
                    Name = a.Name,
                    ServerParentCategoryId = a.ParentCategoryId,
                    Type = a.Type,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            categories.DeletedCategoryIds = await _context.Categories.Where(a => a.UserId == userId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return categories;
        }

        public async Task<CategoryDTO> CreateAsync(CategoryDTO dto)
        {
            if (!await IsCategoryUniqueAsync(dto.ServerUserId, dto.ServerParentCategoryId, dto.Name, dto.Type))
            {
                return null;
            }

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

        public async Task<bool> UpdateAsync(int id, CategoryDTO dto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return false;

            category.Name = dto.Name;
            category.Type = dto.Type;
            category.ParentCategoryId = dto.ServerParentCategoryId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return false;

            var hasChildren = await _context.Categories.AnyAsync(c => c.ParentCategoryId == id);

            if (hasChildren)
                return false;

            var hasOperations = await _context.Operations.AnyAsync(o => o.CategoryId == id);

            if (hasOperations)
                return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsCategoryUniqueAsync(int userId, int? parentCategoryId, string name, TypeCategory type)
        {
            return !await _context.Categories.AnyAsync(c =>
                c.UserId == userId 
                && c.Name == name 
                && c.Type == type 
                && c.ParentCategoryId == parentCategoryId);
        }
    }
}
