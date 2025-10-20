using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class OvertimeRecord
{
    public int RecordId { get; set; }

    public Guid? EmpId { get; set; }

    public DateOnly? Otdate { get; set; }

    public decimal? Hours { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Amount { get; set; }

    public int? PayrollId { get; set; }

    public virtual Employee? Emp { get; set; }

    public virtual Payroll? Payroll { get; set; }
}
