using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class Trip
{
    public int TripId { get; set; }

    public int? DriverId { get; set; }

    public int RouteId { get; set; }

    public string DriverNameSnapshot { get; set; } = null!;

    public string BusNumberSnapshot { get; set; } = null!;

    public string BusRegistrationNumberSnapshot { get; set; } = null!;

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string TripStatus { get; set; } = null!;

    public string? EndReason { get; set; }

    public DateTime? CancellationTime { get; set; }

    public string? CancellationReason { get; set; }

    public int? CancelledByAdminId { get; set; }

    public virtual ICollection<BusLocation> BusLocations { get; set; } = new List<BusLocation>();

    public virtual User? CancelledByAdmin { get; set; }

    public virtual User? Driver { get; set; }

    public virtual Route Route { get; set; } = null!;

    public virtual ICollection<TripCombination> TripCombinationContinuingTrips { get; set; } = new List<TripCombination>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestFinalContinuingTrips { get; set; } = new List<TripCombinationRequest>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestProposedContinuingTrips { get; set; } = new List<TripCombinationRequest>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestRequestedContinuingTrips { get; set; } = new List<TripCombinationRequest>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestTripId1Navigations { get; set; } = new List<TripCombinationRequest>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestTripId2Navigations { get; set; } = new List<TripCombinationRequest>();

    public virtual ICollection<TripCombination> TripCombinationTripId1Navigations { get; set; } = new List<TripCombination>();

    public virtual ICollection<TripCombination> TripCombinationTripId2Navigations { get; set; } = new List<TripCombination>();

    public virtual ICollection<TripStop> TripStops { get; set; } = new List<TripStop>();
}
