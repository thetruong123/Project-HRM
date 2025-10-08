using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Penalty
{
    public int PenaltyId { get; set; }

    public int? EmpId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? Amount { get; set; }

    public DateOnly? PenaltyDate { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Employee? ApprovedByNavigation { get; set; }

    public virtual Employee? Emp { get; set; }
}
