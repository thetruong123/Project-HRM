using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Leaf
{
    public int LeaveId { get; set; }

    public Guid? EmpId { get; set; }

    public string? Type { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? Days { get; set; }

    public string? Status { get; set; }

    public string? RejectReason { get; set; }

    public Guid? ApproverId { get; set; }

    public DateTime? RequestedAt { get; set; }

    public DateTime? DecidedAt { get; set; }

    public virtual Employee? Approver { get; set; }

    public virtual Employee? Emp { get; set; }
}
