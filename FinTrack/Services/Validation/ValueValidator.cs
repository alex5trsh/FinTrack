
namespace FinTrack.Services.Validation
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

        public static bool CheckStringToMaxLength(string value, int max)
        {
            if (value.Length <= max)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckStartAndEndDates(DateTime StartDate, DateTime EndDate)
        {
            if (StartDate.Date < EndDate.Date)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckNumberInRange(decimal value,decimal minValue, decimal maxValue)
        {
            if (value>minValue && value<maxValue)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckIntNumberInRange(int value, int minValue, int maxValue)
        {
            if (value > minValue && value < maxValue)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckCodeInInt(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(code, @"^\d{6}$");
        }
    }
}
