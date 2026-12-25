using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class BusDriverAssignment
{
    public int AssignmentId { get; set; }

    public int? BusId { get; set; }

    public int? DriverId { get; set; }

    public string BusNumberSnapshot { get; set; } = null!;

    public string BusRegistrationNumberSnapshot { get; set; } = null!;

    public string DriverNameSnapshot { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public virtual Bus? Bus { get; set; }

    public virtual User? Driver { get; set; }
}
