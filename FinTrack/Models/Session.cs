
namespace FinTrack.Models
{
    public static class Session
    {
        public static int CurrentUserId { get; set; }

        public static int CurrentServerUserId { get; set; }

        public static int CurrentFamilyMemberId { get; set; }

        public static int CurrentServerFamilyMemberId { get; set; }

        public static int CurrentFamilyId { get; set; }

        public static int CurrentServerFamilyId { get; set; }

        public static DateTime CurrentUserCreatedAt { get; set; }

        public static DateTime LastSync { get; set; }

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
        }

        public static void CreateSession(User user)
        {
            CurrentUserId = user.Id;
            CurrentServerUserId = user.ServerId;
            CurrentFamilyMemberId = user.FamilyMember.Id;
            CurrentServerFamilyMemberId = user.FamilyMember.ServerId;
            CurrentFamilyId = user.FamilyMember.FamilyId;
            CurrentServerFamilyMemberId = user.FamilyMember.ServerFamilyId;
            CurrentUserCreatedAt = user.CreatedAt;
            LastSync = user.LastSync;
        }


    }
}
