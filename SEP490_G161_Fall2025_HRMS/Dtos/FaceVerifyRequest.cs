using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class FaceVerifyRequest
    {
        [Required]
        public string EmpNo { get; set; }
        [Required]
        public IFormFile Image { get; set; }
    }
}
