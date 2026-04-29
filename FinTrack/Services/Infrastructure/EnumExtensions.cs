using System.ComponentModel.DataAnnotations;

namespace FinTrack.Services.Infrastructure
{
    public static class EnumExtensions
    {
        public static string ToDisplay(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());

            var attr = field?
                .GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute;

            return attr?.Name ?? value.ToString();
        }
    }
}
