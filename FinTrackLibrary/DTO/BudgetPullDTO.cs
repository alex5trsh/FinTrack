
namespace FinTrackLibrary.DTO
{
    public class BudgetPullDTO
    {
        public List<BudgetDTO> UpdatedBudgets { get; set; }

        public List<int> DeletedBudgetIds { get; set; }
    }
}
