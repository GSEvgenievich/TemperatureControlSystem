using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperatureControlSystem.Models
{
    public class ReportJournalItem
    {
        public DateTime MeasurementDate { get; set; }
        public string RefrigeratorName { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        public decimal Temperature { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public bool IsNormal { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public string StatusBackground { get; set; } = string.Empty;
        public string StatusForeground { get; set; } = string.Empty;
    }
}
