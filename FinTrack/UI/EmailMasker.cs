using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.UI
{
    public static class EmailMasker
    {
        public static string MaskEmail(string email)
        {
            var parts = email.Split('@');
            var name = parts[0];
            var domainParts = parts[1].Split('.');

            var maskedName = name.Length <= 2
                ? name[0] + "*"
                : name.Substring(0, 2) + new string('*', name.Length - 2);

            var maskedDomain = domainParts[0].Length <= 2
                ? domainParts[0][0] + "*"
                : domainParts[0].Substring(0, 2) + new string('*', domainParts[0].Length - 2);

            return $"{maskedName}@{maskedDomain}.{domainParts[1]}";
        }
    }
}
