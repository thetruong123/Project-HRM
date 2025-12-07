namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class GroupVM
    {
        public int GroupId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? UserCount { get; set; }   // optional nếu backend trả về
    }
    public class GroupViewModel
    {
        public int GroupId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
    public class BulkGroupAssignmentDto
    {
        public int GroupId { get; set; }
        public List<int> UserIds { get; set; } = new List<int>();
    }
}
