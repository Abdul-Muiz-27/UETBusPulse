using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class TripCombinationRequest
{
    public int RequestId { get; set; }

    public int TripId1 { get; set; }

    public int TripId2 { get; set; }

    public int ProposerDriverId { get; set; }

    public int RespondingDriverId { get; set; }

    public decimal MeetingLatitude { get; set; }

    public decimal MeetingLongitude { get; set; }

    public int ProposedContinuingTripId { get; set; }

    public int? RequestedContinuingTripId { get; set; }

    public int? FinalContinuingTripId { get; set; }

    public string RequestStatus { get; set; } = null!;

    public virtual Trip? FinalContinuingTrip { get; set; }

    public virtual Trip ProposedContinuingTrip { get; set; } = null!;

    public virtual User ProposerDriver { get; set; } = null!;

    public virtual Trip? RequestedContinuingTrip { get; set; }

    public virtual User RespondingDriver { get; set; } = null!;

    public virtual Trip TripId1Navigation { get; set; } = null!;

    public virtual Trip TripId2Navigation { get; set; } = null!;
}
