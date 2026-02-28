using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Converters;

public class SelectedRowConverter : IMultiValueConverter
{
    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is UserDisplayModel selectedUser && values[1] is UserDisplayModel currentUser)
        {
            return selectedUser == currentUser ? "selected" : "";
        }
        return "";
    }
}