namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class EmployeeSummaryWorkUnitDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpFullName { get; set; }
        public string EmpNo { get; set; }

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
        public bool IsSubmitted { get; set; }
    }
    public class GetAllSummaryResponseDto
    {
        public List<EmployeeSummaryWorkUnitDto> Summaries { get; set; }
        public bool IsAdmin { get; set; }
        public int? DeptId { get; set; }
        public string DeptName { get; set; }

        // Thêm thông tin phân trang
        public int TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
