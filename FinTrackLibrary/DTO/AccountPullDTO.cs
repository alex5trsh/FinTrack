
namespace FinTrackLibrary.DTO
{
    public class AccountPullDTO
    {
        public List<AccountDTO> UpdatedAccounts { get; set; }

        public List<int> DeletedAccountIds { get; set; }
    }
}
