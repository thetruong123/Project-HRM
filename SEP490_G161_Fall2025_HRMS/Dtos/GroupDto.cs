using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class GroupDto
    {
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
    public class GroupUpdateDto
    {
        [Required]
        public int GroupId { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
    public class BulkGroupAssignmentDto
    {
        [Required]
        public int GroupId { get; set; }
        [Required]
        public List<int> UserIds { get; set; } = new List<int>();
    }
}
