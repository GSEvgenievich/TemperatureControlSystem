using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace TemperatureControlSystem.Converters;

public class ChartHeightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double width)
        {
            if (width < 600)
            {
                return 250; // Маленький график для мобильных
            }
            else if (width < 1200)
            {
                return 350; // Средний график для планшетов
            }
            else
            {
                return 400; // Большой график для десктопа
            }
        }
        return 350;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}