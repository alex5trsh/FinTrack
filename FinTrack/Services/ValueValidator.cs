using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public  class ValueValidator
    {

        public static bool CheckStringForMaxLength(string value, int maxLength)
        {
            if (value.Length > maxLength)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
