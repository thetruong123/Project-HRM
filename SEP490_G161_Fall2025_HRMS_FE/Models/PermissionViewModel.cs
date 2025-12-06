using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class PermissionViewModel
    {
        public int PermissionId { get; set; }
        public int ResourceId { get; set; }
        public string Action { get; set; } = null!;

        // Hứng object Resource con để hiển thị tên Resource (ví dụ: Employee - View)
        public ResourceViewModel? Resource { get; set; }
    }
    public class PermissionDto
    {
        [Required(ErrorMessage = "Vui lòng chọn Tài nguyên")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên hành động (Action)")]
        [Display(Name = "Hành động")]
        public string Action { get; set; } = null!;
    }
    public class PermissionUpdateDto
    {
        [Required]
        public int PermissionId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Tài nguyên")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên hành động (Action)")]
        public string Action { get; set; } = null!;
    }
}
