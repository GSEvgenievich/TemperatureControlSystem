using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace TemperatureControlSystem.Converters;

public class SelectedStateConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 1 && values[0] is bool isSelected && parameter is string property)
        {
            switch (property)
            {
                case "Background":
                    return isSelected
                        ? new SolidColorBrush(Color.Parse("#E3F2FD"))
                        : new SolidColorBrush(Color.Parse("White"));

                case "BorderBrush":
                    return isSelected
                        ? new SolidColorBrush(Color.Parse("#007ACC"))
                        : new SolidColorBrush(Color.Parse("#E0E0E0"));

                case "BorderThickness":
                    return isSelected ? new Avalonia.Thickness(2) : new Avalonia.Thickness(1);
            }
        }

        return parameter switch
        {
            "Background" => new SolidColorBrush(Color.Parse("White")),
            "BorderBrush" => new SolidColorBrush(Color.Parse("#E0E0E0")),
            "BorderThickness" => new Avalonia.Thickness(1),
            _ => null
        };
    }
}