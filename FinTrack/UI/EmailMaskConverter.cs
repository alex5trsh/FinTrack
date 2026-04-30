using System.Globalization;
using System.Windows.Data;

namespace FinTrack.UI
{
    public class EmailMaskConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var email = value as string;

            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
                return email;

            return EmailMasker.MaskEmail(email);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
