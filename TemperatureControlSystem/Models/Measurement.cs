using System;
using System.Collections.Generic;

namespace TemperatureControlSystem.Models;

public partial class Measurement
{
    public int MeasurementId { get; set; }

    public int RefrigeratorId { get; set; }

    public int UserId { get; set; }

    public DateTime MeasurementDate { get; set; }

    public decimal Temperature { get; set; }

    public string? Notes { get; set; }

    public virtual Refrigerator Refrigerator { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
