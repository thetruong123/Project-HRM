using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Kpi
{
    public int Kpiid { get; set; }

    public string? Name { get; set; }

    public string? TargetType { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<EmployeeKpi> EmployeeKpis { get; set; } = new List<EmployeeKpi>();
}
