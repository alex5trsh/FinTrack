using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public  class ValueValidator
    {
        public static bool CheckStringInRange(string value, int min, int max)
        {
            if (value.Length <= max && value.Length>=min)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
