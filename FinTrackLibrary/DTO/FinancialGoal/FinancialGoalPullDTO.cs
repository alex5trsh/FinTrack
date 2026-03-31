namespace FinTrackLibrary.DTO.FinancialGoal
{
    public class FinancialGoalPullDTO
    {
        public List<FinancialGoalDTO> UpdatedFinancialGoals { get; set; }

        public List<int> DeletedFinancialGoalIds { get; set; }
    }
}
