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

    public float? TotalWorkingHours { get; set; }   // Tổng số giờ làm thực tế  

    public float? WorkDayEquivalent { get; set; }   //Số công được tính
    public Guid? CheckedById { get; set; }

    public string? Status { get; set; }

    public string? Note { get; set; }

    public virtual Employee? Emp { get; set; }
    public virtual Employee? CheckedBy { get; set; }
}
