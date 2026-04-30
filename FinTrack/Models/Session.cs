
namespace FinTrack.Models
{
    public static class Session
    {
        public static int CurrentUserId { get; set; }

        public static int CurrentServerUserId { get; set; }

        public static int CurrentFamilyId { get; set; }

        public static int CurrentServerFamilyId { get; set; }

        public static int CurrentFamilyMemberId { get; set; }

        public static int CurrentServerFamilyMemberId { get; set; }

        public static DateTime CurrentUserCreatedAt { get; set; }

        public static DateTime LastSync { get; set; }

        public static bool CurrentIsAdmin { get; set; }

        public static bool IsEmailConfirmed { get; set; }

        public static void Loogout()
        {
            CurrentUserId = -1;
            CurrentServerUserId = -1;
            CurrentFamilyMemberId = -1;
            CurrentServerFamilyMemberId = -1;
            CurrentFamilyId = -1;
            CurrentServerFamilyId = -1;
            CurrentUserCreatedAt = default;
            LastSync = default;
            CurrentIsAdmin = false;
            IsEmailConfirmed = false;
        }

        public static void CreateSession(User user, Family family, FamilyMember familyMember)
        {
            CurrentUserId = user.Id;
            CurrentServerUserId = user.ServerId;
            CurrentUserCreatedAt = user.CreatedAt;
            IsEmailConfirmed = user.IsEmailConfirmed;

            CurrentFamilyId = family.Id;
            CurrentServerFamilyId = family.ServerId;
            LastSync = family.LastSync;

            CurrentFamilyMemberId = familyMember.Id;
            CurrentServerFamilyMemberId = familyMember.ServerId;           
            CurrentIsAdmin = familyMember.IsAdmin;            
        }

        public static void UpdateFamilyContext(Family family, FamilyMember familyMember)
        {
            CurrentFamilyId = family.Id;
            CurrentServerFamilyId = family.ServerId;
            LastSync = family.LastSync;

            CurrentFamilyMemberId = familyMember.Id;
            CurrentServerFamilyMemberId = familyMember.ServerId;
            CurrentIsAdmin = familyMember.IsAdmin;           
        }
    }
}
