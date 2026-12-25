using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class TripStop
{
    public int TripStopId { get; set; }

    public int TripId { get; set; }

    public int StopId { get; set; }

    public int StopOrder { get; set; }

    public virtual Stop Stop { get; set; } = null!;

    public virtual Trip Trip { get; set; } = null!;
}
