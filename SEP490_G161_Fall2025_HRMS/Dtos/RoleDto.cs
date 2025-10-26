using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class RoleDto
    {
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; } 
    }
    public class RoleUpdateDto
    {
        [Required]
        public int RoleId { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
