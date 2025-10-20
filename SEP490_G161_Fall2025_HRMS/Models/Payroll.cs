using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Payroll
{
    public int PayrollId { get; set; }

    public Guid? EmpId { get; set; }

    public DateOnly? PeriodStart { get; set; }

    public DateOnly? PeriodEnd { get; set; }

    public decimal? Gross { get; set; }

    public decimal? Tax { get; set; }

    public decimal? Net { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Employee? Emp { get; set; }

    public virtual ICollection<OvertimeRecord> OvertimeRecords { get; set; } = new List<OvertimeRecord>();

    public virtual ICollection<Payslip> Payslips { get; set; } = new List<Payslip>();
}
