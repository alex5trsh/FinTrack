namespace FinTrackLibrary.DTO.Family
{
    public class FamilyContextPullDTO
    {
        public bool IsMemberAdmin {  get; set; }

        public FamilyMemberDTO CurrentFamilyMember { get; set; }

        public FamilyDTO FamilyDTO { get; set; }

        public List<FamilyMemberDTO> UpdatedFamilyMembers { get; set; }

        public List<int> DeletedFamilyMemberIds { get; set; }
    }
}
