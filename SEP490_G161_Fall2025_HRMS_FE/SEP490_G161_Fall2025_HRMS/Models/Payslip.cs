using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Payslip
{
    public int PayslipId { get; set; }

    public int? PayrollId { get; set; }

    public string? FilePath { get; set; }

    public DateTime? IssuedAt { get; set; }

    public virtual Payroll? Payroll { get; set; }
}
