using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class DeptSummaryDto
    {
        public int Id { get; set; }
        public int DeptId { get; set; }
        public string DeptName { get; set; } = null!;
        public string Abbreviation { get; set; } = null!;
        public int Year { get; set; }
        public int Month { get; set; }
        public float TotalWorkUnits { get; set; }
        public string Status { get; set; }
        public bool AcceptedByDirector { get; set; } = false;
        public bool IsLocked { get; set; } = false;

    }
}
