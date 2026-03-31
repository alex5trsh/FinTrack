namespace FinTrackLibrary.DTO.Budget
{
    public class BudgetPullDTO
    {
        public List<BudgetDTO> UpdatedBudgets { get; set; }

        public List<int> DeletedBudgetIds { get; set; }
    }
}
