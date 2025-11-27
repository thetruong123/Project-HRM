using System.Reflection.Metadata.Ecma335;

namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class EmployeeSummaryWorkUnit
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public int? DeptId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public float TotalWorkUnits { get; set; }
        public Guid? CheckedById { get; set; }
        public bool AcceptedByManager { get; set; } = false;
        public bool AcceptedByDirector { get; set; } = false;
        public bool isLocked { get; set; } = false;
        public bool isSubmitted { get; set; } = false;
        public virtual Employee Emp { get; set; }
        public virtual Employee? CheckedBy { get; set; }

        public virtual Department Dept { get; set; }
    }
}
