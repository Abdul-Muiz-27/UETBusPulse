using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class Route
{
    public int RouteId { get; set; }

    public string RouteName { get; set; } = null!;

    public string? Description { get; set; }

    public string StartingPoint { get; set; } = null!;

    public string EndingPoint { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<BusRouteAssignment> BusRouteAssignments { get; set; } = new List<BusRouteAssignment>();

    public virtual ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();

    public virtual Trip? Trip { get; set; }
}
