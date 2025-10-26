using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class ResourceDto
    {
        [Required]
        public string ResourceName { get; set; } = null!;
        public string? ResourceType { get; set; } = "API";
        [Required]
        public string ResourcePath { get; set; } = null!;
        public string? Description { get; set; }
    }
    public class ResourceUpdateDto
    {
        [Required]
        public int ResourceId { get; set; }
        public string? ResourceName { get; set; } 
        public string? ResourceType { get; set; } = "API";
        public string? ResourcePath { get; set; } 
        public string? Description { get; set; }
    }
}
