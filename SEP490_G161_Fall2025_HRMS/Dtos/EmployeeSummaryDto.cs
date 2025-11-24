using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class GetAllSummaryResponseDto
    {
        public bool IsAdmin { get; set; }
        public int? DeptId { get; set; }
        public string DeptName { get; set; }
        public List<EmployeeSummaryDto> Summaries { get; set; }
    }
    public class EmployeeSummaryDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpFullName { get; set; }

        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string DeptAbbreviation { get; set; }

        public int Year { get; set; }
        public int Month { get; set; }
        public float TotalWorkUnits { get; set; }

        public string? AcceptedByManagerName { get; set; }

        public bool AcceptedByManager { get; set; }
        public bool AcceptedByDirector { get; set; }
        public bool IsLocked { get; set; }
    }
}
