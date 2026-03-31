namespace FinTrackLibrary.DTO.Account
{
    public class AccountPullDTO
    {
        public List<AccountDTO> UpdatedAccounts { get; set; }

        public List<int> DeletedAccountIds { get; set; }
    }
}
