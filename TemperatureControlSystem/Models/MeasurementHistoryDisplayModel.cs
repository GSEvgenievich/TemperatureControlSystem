using System;

namespace TemperatureControlSystem.Models;

public class MeasurementHistoryDisplayModel
{
    public int MeasurementId { get; set; }
    public DateTime MeasurementDate { get; set; }
    public string RefrigeratorName { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public decimal Temperature { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusBackground { get; set; } = string.Empty;
    public string StatusForeground { get; set; } = string.Empty;
}