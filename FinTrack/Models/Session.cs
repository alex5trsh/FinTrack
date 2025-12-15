using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Models
{
    public static class Session
    {
        public static int CurrentUserId { get; set; }

        public static DateTime CurrentUserDateOfRegistration { get; set; }

        public static void Loogout()
        {
            CurrentUserId = -1;
            CurrentUserDateOfRegistration = default;
        }
    }
}
