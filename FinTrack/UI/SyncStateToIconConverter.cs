using FinTrack.Models.Enums;
using System.Globalization;
using System.Windows.Data;

namespace FinTrack.UI
{
    public class SyncStateToIconConverter: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not SyncState state)
                return "";

            return state switch
            {
                SyncState.Synchronized => "\uE73E",
                SyncState.Updated => "\uE895",
                SyncState.Created => "\uE895",
                SyncState.Deleted => "\uE895",
                _ => ""
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
