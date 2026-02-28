using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Globalization;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Converters;

public class SelectedBackgroundConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is UserDisplayModel selectedUser && values[1] is UserDisplayModel currentUser)
        {
            return selectedUser == currentUser
                ? new SolidColorBrush(Color.Parse("#E3F2FD"))
                : new SolidColorBrush(Color.Parse("White"));
        }
        return new SolidColorBrush(Color.Parse("White"));
    }
}

public class SelectedBorderConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is UserDisplayModel selectedUser && values[1] is UserDisplayModel currentUser)
        {
            return selectedUser == currentUser
                ? new SolidColorBrush(Color.Parse("#007ACC"))
                : new SolidColorBrush(Color.Parse("#E0E0E0"));
        }
        return new SolidColorBrush(Color.Parse("#E0E0E0"));
    }
}

public class SelectedThicknessConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is UserDisplayModel selectedUser && values[1] is UserDisplayModel currentUser)
        {
            return selectedUser == currentUser ? new Avalonia.Thickness(2) : new Avalonia.Thickness(1);
        }
        return new Avalonia.Thickness(1);
    }
}