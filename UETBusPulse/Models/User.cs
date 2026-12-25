using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<AdminAuditLog> AdminAuditLogs { get; set; } = new List<AdminAuditLog>();

    public virtual BusDriverAssignment? BusDriverAssignment { get; set; }

    public virtual ICollection<Trip> TripCancelledByAdmins { get; set; } = new List<Trip>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestProposerDrivers { get; set; } = new List<TripCombinationRequest>();

    public virtual ICollection<TripCombinationRequest> TripCombinationRequestRespondingDrivers { get; set; } = new List<TripCombinationRequest>();

    public virtual Trip? TripDriver { get; set; }
}
