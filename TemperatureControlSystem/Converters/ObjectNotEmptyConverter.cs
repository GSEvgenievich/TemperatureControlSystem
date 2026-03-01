using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace TemperatureControlSystem.Converters;

public class ObjectNotEmptyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string str)
            return !string.IsNullOrEmpty(str);

        return value != null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}