using FinTrackLibrary.DTO.Family;

namespace FinTrackLibrary.DTO.Auth
{
    public class AuthResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsEmailConfirmed { get; set; }

        public FamilyDTO Family { get; set; }

        public FamilyMemberDTO FamilyMember { get; set; }
    }
}
