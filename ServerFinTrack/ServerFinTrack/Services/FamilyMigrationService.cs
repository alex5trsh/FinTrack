using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Data;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services
{
    public class FamilyMigrationService
    {
        private readonly ServerFinTrackContext _context;

        public FamilyMigrationService(ServerFinTrackContext context) 
        { 
            _context = context;
        }

        public async Task<bool> LeaveFamilyAsync(FamilyMember familyMember)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var newFamily = new Family
                {
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Families.Add(newFamily);
                await _context.SaveChangesAsync();

                var newFamilyMember = new FamilyMember
                {
                    UserId = familyMember.UserId,
                    FamilyId = newFamily.Id,
                    IsAdmin = true,
                    CreatedAt = familyMember.CreatedAt,
                    UpdatedAt = DateTime.UtcNow                 
                };

                _context.FamilyMembers.Add(newFamilyMember);
                await _context.SaveChangesAsync();

                var oldFamilyId = familyMember.FamilyId;
                var oldFamilyMemverId = familyMember.Id;

                var categoryMap = await CloneCategories(oldFamilyId, newFamily.Id);

                await ApplyRemapAsync(categoryMap, oldFamilyMemverId, newFamilyMember.Id );
                familyMember.DeleteFamilyMember();

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> JoinFamilyAsync(FamilyMember familyMember, int userId, int newFamilyId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var newFamilyMember = new FamilyMember
                {
                    UserId = userId,
                    FamilyId = newFamilyId,
                    IsAdmin = false,
                    CreatedAt = familyMember.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                };
                await _context.FamilyMembers.AddAsync(newFamilyMember);

                var categoryMap = await MergeCategories(familyMember.FamilyId, newFamilyId);
                await ApplyRemapAsync(categoryMap, familyMember.Id, newFamilyMember.Id);

                familyMember.DeleteFamilyMember();
                var family = await _context.Families.FirstOrDefaultAsync(x => x.Id == familyMember.FamilyId
                && !x.IsDeleted);
                if (family == null)
                    return false;

                family.DeleteFamily();
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        private async Task<Dictionary<int, int>> MergeCategories(int oldFamilyId, int newFamilyId)
        {
            var userCategories = await _context.Categories
                .Where(x => x.FamilyId == oldFamilyId && !x.IsDeleted)
                .ToListAsync();

            var familyCategories = await _context.Categories
                .Where(x => x.FamilyId == newFamilyId && !x.IsDeleted)
                .ToListAsync();

            var map = new Dictionary<int, int>();

            var familyLookup = familyCategories.ToDictionary(x => (x.Name, x.Type, x.ParentCategoryId),x => x);

            var newCategories = new List<(Category newCategory, int oldId)>();

            var roots = userCategories.Where(x => x.ParentCategoryId == null);

            foreach (var category in roots)
            {
                var key = (category.Name, category.Type, (int?)null);

                if (familyLookup.TryGetValue(key, out var match))
                    map[category.Id] = match.Id;
                else
                {
                    var newCategory = new Category
                    {
                        FamilyId = newFamilyId,
                        Name = category.Name,
                        Type = category.Type,                        
                        CreatedAt = category.CreatedAt,
                        UpdatedAt = DateTime.UtcNow
                    };

                    newCategories.Add((newCategory, category.Id));
                    familyLookup[key] = newCategory;
                }
                category.DeleteCategory();
            }

            if (newCategories.Count > 0)
            {
                await _context.Categories.AddRangeAsync(newCategories.Select(x => x.newCategory));
                await _context.SaveChangesAsync();
                foreach (var (newCategory, oldId) in newCategories)
                    map[oldId] = newCategory.Id;
            }

            newCategories.Clear();

            var children = userCategories.Where(x => x.ParentCategoryId != null);

            foreach (var category in children)
            {
                map.TryGetValue(category.ParentCategoryId.Value, out var newParentCategoryId);

                var key = (category.Name, category.Type, (int?)newParentCategoryId);

                if (familyLookup.TryGetValue(key, out var match))
                    map[category.Id] = match.Id;
                else
                {
                    var newCategory = new Category
                    {
                        FamilyId = newFamilyId,
                        ParentCategoryId = newParentCategoryId,
                        Name = category.Name,
                        Type = category.Type,
                        CreatedAt = category.CreatedAt,
                        UpdatedAt = DateTime.UtcNow
                    };

                    newCategories.Add((newCategory, category.Id));
                    familyLookup[key] = newCategory;
                }
                category.DeleteCategory();
            }

            if (newCategories.Count > 0)
            {
                await _context.Categories.AddRangeAsync(newCategories.Select(x => x.newCategory));
                await _context.SaveChangesAsync();

                foreach (var (newCat, oldId) in newCategories)
                    map[oldId] = newCat.Id;
            }

            return map;
        }

        private async Task<Dictionary<int, int>> CloneCategories(int oldFamilyId, int newFamilyId)
        {
            var categories = await _context.Categories
                .Where(x => x.FamilyId == oldFamilyId && !x.IsDeleted).ToListAsync();

            var newCategories = new List<Category>();

            foreach (var category in categories)
            {
                newCategories.Add(new Category
                {
                    Name = category.Name,
                    ParentCategoryId = category.ParentCategoryId,
                    Type = category.Type,
                    FamilyId = newFamilyId,
                    CreatedAt = category.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                });           
            }
            _context.Categories.AddRange(newCategories);
            await _context.SaveChangesAsync();

            var categoryMap = new Dictionary<int, int>();

            for (int i = 0; i < categories.Count; i++)
            {
                categoryMap[categories[i].Id] = newCategories[i].Id;
            }

            foreach (var newCategory in newCategories)
            {
                if (newCategory.ParentCategoryId.HasValue &&
                    categoryMap.TryGetValue(newCategory.ParentCategoryId.Value, out var newParentId))
                {
                    newCategory.ParentCategoryId = newParentId;
                }
            }
            await _context.SaveChangesAsync();

            return categoryMap;
        }

        private async Task ApplyRemapAsync(Dictionary<int, int> categoryMap, int oldFamilyMemberId,
            int newFamilyMemberId)
        {
            await _context.Accounts.Where(x => x.FamilyMemberId == oldFamilyMemberId && !x.IsDeleted)
                .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.FamilyMemberId, newFamilyMemberId)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

            await _context.FinancialGoals.Where(x => x.FamilyMemberId == oldFamilyMemberId && !x.IsDeleted)
                .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.FamilyMemberId, newFamilyMemberId)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

            var now = DateTime.UtcNow;

            var operations = await _context.Operations
                .Where(x => x.FamilyMemberId == oldFamilyMemberId && !x.IsDeleted)
                .ToListAsync();

            foreach (var operation in operations)
            {
                operation.FamilyMemberId = newFamilyMemberId;

                if (operation.CategoryId is int oldCategoryId &&
                    categoryMap.TryGetValue(oldCategoryId, out var newCategoryId))
                {
                    operation.CategoryId = newCategoryId;
                    operation.UpdatedAt = now;
                }
            }

            var budgets = await _context.Budgets
                .Where(x => x.FamilyMemberId == oldFamilyMemberId && !x.IsDeleted).ToListAsync();
            foreach (var budget in budgets)
            {
                budget.FamilyMemberId = newFamilyMemberId;
                if (budget.CategoryId is int oldCategoryId &&
                    categoryMap.TryGetValue(oldCategoryId, out var newCategoryId))
                {
                    budget.CategoryId = newCategoryId;
                    budget.UpdatedAt = now;
                }
            }

            var reminders = await _context.Reminders
                .Where(x => x.FamilyMemberId == oldFamilyMemberId && !x.IsDeleted).ToListAsync();
            foreach (var reminder in reminders)
            {
                reminder.FamilyMemberId = newFamilyMemberId;
                if (reminder.CategoryId is int oldCategoryId &&
                    categoryMap.TryGetValue(oldCategoryId, out var newCategoryId))
                {
                    reminder.CategoryId = newCategoryId;
                    reminder.UpdatedAt = now;
                }
            }
        }
    }
}
