using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace TemperatureControlSystem.Converters;

public class WidthToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double width && parameter is string mode)
        {
            if (mode == "Desktop")
                return width >= 700;
            else if (mode == "Mobile")
                return width < 700;
        }
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class TabWidthToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double width && parameter is string mode)
        {
            if (mode == "Desktop")
                return width >= 618.4;
            else if (mode == "Mobile")
                return width < 618.4;
        }
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}