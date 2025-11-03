namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class DepartmentSummaryDto
    {
        public string Name { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public class PayrollMonthDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Total { get; set; }
    }


    public class TopLeaveDto
    {
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Days { get; set; }
    }


}
