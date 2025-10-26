using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class PermissionDto
    {
        [Required]
        public int ResourceId { get; set; }
        [Required]

        public string Action { get; set; } = null!;
    }
    public class PermissionUpdateDto
    {
        [Required]
        public int PermissionId { get; set; }
        [Required]
        public int ResourceId { get; set; }
        [Required]

        public string Action { get; set; } = null!;
    }
}
