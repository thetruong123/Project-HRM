using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class AuditLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public string? Entity { get; set; }

    public int? EntityId { get; set; }

    public DateTime? Timestamp { get; set; }

    public string? Detail { get; set; }

    public virtual User? User { get; set; }
}
