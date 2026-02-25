using System;
using System.Collections.Generic;

namespace TemperatureControlSystem.Models;

public partial class Location
{
    public int LocationId { get; set; }

    public string LocationName { get; set; } = null!;

    public virtual ICollection<Refrigerator> Refrigerators { get; set; } = new List<Refrigerator>();
}
