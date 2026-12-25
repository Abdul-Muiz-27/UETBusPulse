using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class BusLocation
{
    public long LocationId { get; set; }

    public int TripId { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public DateTime RecordedAt { get; set; }

    public virtual Trip Trip { get; set; } = null!;
}
