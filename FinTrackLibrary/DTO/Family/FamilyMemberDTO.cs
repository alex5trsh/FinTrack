using FinTrackLibrary.DTO.User;

namespace FinTrackLibrary.DTO.Family
{
    public class FamilyMemberDTO
    {
        public int ServerId { get; set; }

        public int ServerUserId { get; set; }

        public int ServerFamilyId { get; set; }

        public bool IsAdmin { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public UserInfoDTO User { get; set; }
    }

}
