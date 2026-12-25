using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class Stop
{
    public int StopId { get; set; }

    public string StopName { get; set; } = null!;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();

    public virtual ICollection<TripStop> TripStops { get; set; } = new List<TripStop>();
}
