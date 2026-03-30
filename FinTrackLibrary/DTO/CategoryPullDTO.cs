
namespace FinTrackLibrary.DTO
{
    public class CategoryPullDTO
    {
        public List<CategoryDTO> UpdatedCategories { get; set; }

        public List<int> DeletedCategoryIds { get; set; }
    }
}
