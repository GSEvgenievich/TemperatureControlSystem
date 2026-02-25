using System;

namespace TemperatureControlSystem.Models;

public class MeasurementDisplayModel
{
    public int MeasurementId { get; set; }
    public DateTime MeasurementDate { get; set; }
    public decimal Temperature { get; set; }
    public string Notes { get; set; }
    public string UserFullName { get; set; }
    public string StatusText { get; set; }
    public string StatusColor { get; set; }
    public string StatusBackground { get; set; }
}