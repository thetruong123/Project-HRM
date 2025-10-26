namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class DepartmentViewModel
    {
        public int DeptID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentID { get; set; }
        public Guid? HeadEmpID { get; set; }
    }
}
