using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Models
{

    public class ResourceViewModel
    {
        public int ResourceId { get; set; }

        [Display(Name = "Tên Tài Nguyên")]
        public string ResourceName { get; set; } = null!;

        [Display(Name = "Loại")]
        public string? ResourceType { get; set; }

        [Display(Name = "Đường dẫn API")]
        public string? ResourcePath { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        // Có thể API trả về Permission đi kèm, thêm vào để tránh lỗi null nếu cần hiển thị
        public List<object> Permissions { get; set; } = new List<object>();
    }
    
    public class ResourceCreateDto
    {
        [Display(Name = "Tên Tài Nguyên")]
        [Required(ErrorMessage = "Vui lòng nhập tên tài nguyên")]
        public string ResourceName { get; set; } = null!;

        [Display(Name = "Loại Tài Nguyên")]
        public string? ResourceType { get; set; }

        [Display(Name = "Đường dẫn API (Path)")]
        [Required(ErrorMessage = "Vui lòng nhập đường dẫn API")]
        public string? ResourcePath { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }
    }
    public class ResourceUpdateDto
    {
        [Required]
        public int ResourceId { get; set; }

        [Display(Name = "Tên Tài Nguyên")]
        [Required(ErrorMessage = "Vui lòng nhập tên tài nguyên")]
        public string? ResourceName { get; set; }

        [Display(Name = "Loại Tài Nguyên")]
        public string? ResourceType { get; set; }

        [Display(Name = "Đường dẫn API (Path)")]
        [Required(ErrorMessage = "Vui lòng nhập đường dẫn API")]
        public string? ResourcePath { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }
    }

}
