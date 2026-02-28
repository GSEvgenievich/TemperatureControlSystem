using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace TemperatureControlSystem.Converters;

public class DeviceTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double width)
        {
            return width < 600 ? "Mobile" : "Desktop";
        }
        return "Desktop";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}