using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Attendance
{
    public int AttId { get; set; }

    public Guid? EmpId { get; set; }

    public DateOnly? AttDate { get; set; }

    public TimeOnly? CheckIn { get; set; }

    public TimeOnly? CheckOut { get; set; }

    public string? Status { get; set; }

    public string? Note { get; set; }

    public virtual Employee? Emp { get; set; }
}
