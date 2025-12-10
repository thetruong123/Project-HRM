namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class DepartmentDtos
    {
    }
    public class MergeDepartmentsRequest
    {
        public List<int> SourceDeptIds { get; set; } = new();
        public string NewDeptName { get; set; } = string.Empty;
        public string NewDeptAbbreviation { get; set; } = string.Empty;
        public int? ParentDeptId { get; set; } // optional
    }

    public class AppointHeadReq
    {
        public Guid NewHeadId { get; set; }
    }
}
