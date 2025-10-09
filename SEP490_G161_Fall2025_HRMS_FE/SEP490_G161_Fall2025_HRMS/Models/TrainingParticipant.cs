using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class TrainingParticipant
{
    public int TrainingId { get; set; }

    public int EmpId { get; set; }

    public string? Status { get; set; }

    public decimal? Score { get; set; }

    public virtual Employee Emp { get; set; } = null!;

    public virtual Training Training { get; set; } = null!;
}
