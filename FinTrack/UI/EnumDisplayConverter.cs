using FinTrack.Services.Infrastructure;
using System.Globalization;
using System.Windows.Data;

namespace FinTrack.UI
{
    public class EnumDisplayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Enum e ? e.ToDisplay() : value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
