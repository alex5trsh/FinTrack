
namespace FinTrack.Models
{
    public static class Session
    {
        public static int CurrentUserId { get; set; }

        public static int CurrentServerUserId { get; set; }

        public static DateTime CurrentUserDateOfRegistration { get; set; }

        public static DateTime LastSync { get; set; }

        public static void Loogout()
        {
            CurrentUserId = -1;
            CurrentServerUserId = -1;
            CurrentUserDateOfRegistration = default;
            LastSync = default;
        }
    }
}
