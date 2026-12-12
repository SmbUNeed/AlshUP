using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AlshUP.Converters;

public class ISConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string path)
            return "/images/" + path;
        return "/images/icon.png";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}