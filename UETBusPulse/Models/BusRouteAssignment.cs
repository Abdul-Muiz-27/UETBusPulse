using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class BusRouteAssignment
{
    public int BusRouteAssignmentId { get; set; }

    public int? BusId { get; set; }

    public int RouteId { get; set; }

    public string BusNumberSnapshot { get; set; } = null!;

    public string BusRegistrationNumberSnapshot { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public virtual Bus? Bus { get; set; }

    public virtual Route Route { get; set; } = null!;
}
