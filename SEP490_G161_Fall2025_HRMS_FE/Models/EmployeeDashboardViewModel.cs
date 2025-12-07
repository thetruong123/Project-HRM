using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Collections.Generic;

public class EmployeeDashboardViewModel
{
    public EmployeeDto Employee { get; set; }
    public List<OvertimeRecordDto> TodayOvertimes { get; set; } = new();
}
