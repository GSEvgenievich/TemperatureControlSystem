using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Converters
{
    public class ReportTypeToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ReportTypeItem reportType && parameter is string id)
            {
                return reportType.Id == id;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter is string id)
            {
                return new ReportTypeItem { Id = id };
            }
            return null;
        }
    }
}
