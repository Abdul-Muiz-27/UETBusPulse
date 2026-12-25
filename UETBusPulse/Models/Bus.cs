using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class Bus
{
    public int BusId { get; set; }

    public string BusNumber { get; set; } = null!;

    public string RegistrationNumber { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual BusDriverAssignment? BusDriverAssignment { get; set; }

    public virtual BusRouteAssignment? BusRouteAssignment { get; set; }
}
