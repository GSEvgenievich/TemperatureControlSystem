using System;
using System.Collections.Generic;

namespace TemperatureControlSystem.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserLogin { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public string UserFullName { get; set; } = null!;

    public string UserPosition { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();

    public virtual Role Role { get; set; } = null!;
}
