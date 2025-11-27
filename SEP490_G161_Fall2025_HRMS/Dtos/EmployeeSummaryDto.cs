using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class GetSummaryRequestDto
    {
        public int? Month { get; set; }
        public int? Year { get; set; }

        // Các tham số tìm kiếm
        public string KeywordName { get; set; } // Tìm theo tên
        public string KeywordEmpNo { get; set; } // Tìm theo mã NV

        // Các tham số phân trang
        public int PageIndex { get; set; } = 1; // Mặc định trang 1
        public int PageSize { get; set; } = 10; // Mặc định 10 dòng
    }
    public class GetAllSummaryResponseDto
    {
        public bool IsAdmin { get; set; }
        public int? DeptId { get; set; }
        public string DeptName { get; set; }
        // Thêm thông tin phân trang
        public int TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public List<EmployeeSummaryDto> Summaries { get; set; }
    }
    public class EmployeeSummaryDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; }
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
        public bool IsSubmitted { get; set; }
    }
}
