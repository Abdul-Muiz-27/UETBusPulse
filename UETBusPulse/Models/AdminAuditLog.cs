using System;
using System.Collections.Generic;

namespace UETBusPulse.Models;

public partial class AdminAuditLog
{
    public long AuditLogId { get; set; }

    public int? AdminId { get; set; }

    public string AdminNameSnapshot { get; set; } = null!;

    public string ActionType { get; set; } = null!;

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string? Description { get; set; }

    public DateTime ActionTime { get; set; }

    public virtual User? Admin { get; set; }
}
