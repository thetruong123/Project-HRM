using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class OvertimeRequest
{
    public int Otid { get; set; }

    public Guid? EmpId { get; set; }

    public DateOnly? RequestDate { get; set; }

    public DateOnly Otdate { get; set; }

    public decimal Hours { get; set; }

    public string? Reason { get; set; }

    public string? Status { get; set; }

    public Guid? ApproverId { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public virtual Employee? Approver { get; set; }

    public virtual Employee? Emp { get; set; }
}
