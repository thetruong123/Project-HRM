using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class EmployeeKpi
{
    public int EmpId { get; set; }

    public int Kpiid { get; set; }

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public decimal? Target { get; set; }

    public decimal? Achieved { get; set; }

    public int? ReviewedBy { get; set; }

    public virtual Employee Emp { get; set; } = null!;

    public virtual Kpi Kpi { get; set; } = null!;

    public virtual Employee? ReviewedByNavigation { get; set; }
}
