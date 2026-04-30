using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FinTrack.UI
{
    public class CanDeleteConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool hasInternet = values[0] is bool b1 && b1;
            bool isAdmin = values[1] is bool b2 && b2;
            int rowId = (int)values[2];
            int currentId = (int)values[3];

            if (!hasInternet)
                return Visibility.Collapsed;

            if (!isAdmin)
                return Visibility.Collapsed;

            if (rowId == currentId)
                return Visibility.Collapsed;

            return Visibility.Visible;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
