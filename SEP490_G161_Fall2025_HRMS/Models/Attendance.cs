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
    //Ký hiệu chấm công (VD: "X", "P", "KP", "Ô"...)
    public string? Symbol { get; set; }
    //Phân loại để tính tổng (0: Không xác định, 1: Hưởng lương, 2: Không lương, 3: BHXH)
    public int LeaveType { get; set; } = 0;
    public virtual Employee? Emp { get; set; }
    public virtual Employee? CheckedBy { get; set; }
}
public enum AttendanceLeaveType
{
    None = 0,
    SalaryPaid = 1,     // Cộng vào cột "Số công hưởng lương thời gian" (Đi làm, Phép, Lễ)
    Unpaid = 2,         // Cộng vào cột "Số công nghỉ không lương" (Việc riêng, Nghỉ không phép)
    InsurancePaid = 3   // Cộng vào cột "Số công hưởng BHXH" (Ốm, Thai sản)
}