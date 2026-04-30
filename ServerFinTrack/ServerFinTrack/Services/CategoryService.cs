using FinTrackLibrary.DTO.Category;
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

        public async Task<List<CategoryDTO>> GetAsync(int familyId)
        {
            return await _context.Categories.Where(a => a.FamilyId == familyId
                && !a.IsDeleted)
                .Select(a => new CategoryDTO
                {
                    ServerId = a.Id,
                    ServerFamilyId = a.FamilyId,
                    Name = a.Name,
                    ServerParentCategoryId = a.ParentCategoryId,
                    Type = a.Type,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }
        
        public async Task<CategoryPullDTO> GetAsync(int familyId, DateTime lastSync)
        {
            var categories = new CategoryPullDTO();
            categories.UpdatedCategories = await _context.Categories.Where(a => a.FamilyId == familyId
                && a.UpdatedAt > lastSync && !a.IsDeleted)
                .Select(a => new CategoryDTO
                {
                    ServerId = a.Id,
                    ServerFamilyId = a.FamilyId,
                    Name = a.Name,
                    ServerParentCategoryId = a.ParentCategoryId,
                    Type = a.Type,
                    UpdatedAt = a.UpdatedAt,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            categories.DeletedCategoryIds = await _context.Categories.Where(a => a.FamilyId == familyId
                && a.UpdatedAt > lastSync && a.IsDeleted)
                .Select(a => a.Id)
                .ToListAsync();

            return categories;
        }
        
        public async Task<CategoryDTO> CreateAsync(CategoryDTO dto)
        {
            if (!await IsCategoryUniqueAsync(dto.ServerFamilyId, dto.ServerParentCategoryId, dto.Name, dto.Type))
            {
                return null;
            }

            var category = new Category(dto.ServerFamilyId, dto.ServerParentCategoryId, dto.Name, dto.Type,
                dto.CreatedAt, DateTime.UtcNow);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDTO
            {
                ServerId = category.Id,
                Name = category.Name,
                ServerParentCategoryId = category.ParentCategoryId,
                Type = category.Type,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        public async Task<DateTime?> UpdateAsync(CategoryDTO dto)
        {
            if (dto.ServerId == null)
            {
                return null;
            }

            var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == dto.ServerId.Value
                && !x.IsDeleted);

            if (category == null)
                return null;

            category.Name = dto.Name;
            category.Type = dto.Type;
            category.ParentCategoryId = dto.ServerParentCategoryId;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return category.UpdatedAt;
        }
       
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(a => a.Id == id
            && !a.IsDeleted);

            if (category == null)
                return false;

            var hasChildren = await _context.Categories.AnyAsync(c => c.ParentCategoryId == id);

            if (hasChildren)
                return false;

            var hasOperations = await _context.Operations.AnyAsync(o => o.CategoryId == id);

            if (hasOperations)
                return false;

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsCategoryUniqueAsync(int familyId, int? parentCategoryId, string name, TypeCategory type)
        {
            return !await _context.Categories.AnyAsync(c =>
                c.FamilyId == familyId 
                && c.Name == name 
                && c.Type == type 
                && c.ParentCategoryId == parentCategoryId);
        }
    }
}
