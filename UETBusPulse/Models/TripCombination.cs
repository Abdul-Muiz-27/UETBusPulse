using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class TripCombination
{
    public int CombinationId { get; set; }

    public int TripId1 { get; set; }

    public int TripId2 { get; set; }

    public decimal MeetingLatitude { get; set; }

    public decimal MeetingLongitude { get; set; }

    public int ContinuingTripId { get; set; }

    public virtual Trip ContinuingTrip { get; set; } = null!;

    public virtual Trip TripId1Navigation { get; set; } = null!;

    public virtual Trip TripId2Navigation { get; set; } = null!;
}
