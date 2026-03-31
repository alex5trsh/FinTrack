namespace FinTrackLibrary.DTO.Operation
{
    public class OperationPullDTO
    {
        public List<OperationDTO> UpdatedOperations { get; set; }

        public List<int> DeletedOperationIds { get; set; }
    }
}
