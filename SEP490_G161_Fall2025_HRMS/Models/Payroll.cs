using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Payroll
{
    public int PayrollId { get; set; }

    public Guid? EmpId { get; set; }

    public DateOnly? PeriodStart { get; set; }

    public DateOnly? PeriodEnd { get; set; }

    public decimal? Gross { get; set; } // Total earnings before deductions

    public decimal? Tax { get; set; }   // Total tax deductions

    public decimal? Net { get; set; }   // Total earnings after deductions
    public decimal? Insurance { get; set; } // Total insurance deductions
    public decimal? Advance { get; set; } // Salary advance deductions
    public decimal? Loan { get; set; } // Loan repayments deductions

    public DateTime? CreatedAt { get; set; }

    public virtual Employee? Emp { get; set; }

    public virtual ICollection<OvertimeRecord> OvertimeRecords { get; set; } = new List<OvertimeRecord>();

    public virtual ICollection<Payslip> Payslips { get; set; } = new List<Payslip>();
}
