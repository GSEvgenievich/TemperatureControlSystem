using System;
using System.Collections.Generic;

namespace TemperatureControlSystem.Models;

public partial class Refrigerator
{
    public int RefrigeratorId { get; set; }

    public string RefrigeratorName { get; set; } = null!;

    public int LocationId { get; set; }

    public decimal MinTemp { get; set; }

    public decimal MaxTemp { get; set; }

    public int ReminderHours { get; set; }

    public bool IsActive { get; set; }

    public virtual Location Location { get; set; } = null!;

    public virtual ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();
}
