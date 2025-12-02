using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class DepartmentSummaryWorkUnit
    {
        public int Id { get; set; }
        public int DeptId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public float TotalWorkUnits { get; set; }
        // --- THÊM MỚI ---
        // Lưu các trạng thái: "Draft", "Submitted", "Approved", "Rejected"
        [StringLength(50)]
        public string Status { get; set; } = "Draft";
        public bool AcceptedByDirector { get; set; } = false;
        public bool IsLocked { get; set; } = false;

        public virtual Department Dept { get; set; }
    }
}
