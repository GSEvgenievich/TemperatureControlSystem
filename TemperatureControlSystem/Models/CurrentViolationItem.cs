using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperatureControlSystem.Models
{
    public class CurrentViolationItem: ReportJournalItem
    {
        public decimal MinNormal { get; set; }
        public decimal MaxNormal { get; set; }
        public string Deviation { get; set; } = string.Empty;
    }
}
