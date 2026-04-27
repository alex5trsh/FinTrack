using FinTrackLibrary.Models.Enums;

namespace FinTrackLibrary.DTO.Account
{
    public class AccountDTO
    {
        public int? ServerId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int ServerFamilyId { get; set; }

        public string Name { get; set; }

        public TypeAccount Type { get; set; }

        public decimal CurrentBalance { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

    }
}
