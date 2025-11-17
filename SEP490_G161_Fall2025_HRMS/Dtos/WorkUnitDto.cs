using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class AddWorkUnitDtoDto
    {
        [Required]
        public Guid CheckedId { get; set; }
        [Required]

        public int AttId { get; set; }
        [Required]
        [Range(0,1)]
        public float WorkUnits { get; set; }
        public string? Reason { get; set; }
    }
    public class UpdateWorkUnitDtoDto
    {
        [Required]
        public Guid CheckedId { get; set; }
        [Required]

        public int AttId { get; set; }
        [Required]
        [Range(0, 1)]
        public float WorkUnits { get; set; }
        [Required]
        public string Reason { get; set; } = null!;
    }
}
