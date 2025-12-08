using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
 
    public class ChangePasswordDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu hiện tại là bắt buộc.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu mới là bắt buộc.")]
        [DataType(DataType.Password)]
        [MinLength(2, ErrorMessage = "Mật khẩu mới phải ít nhất 6 ký tự.")]
        public string NewPassword { get; set; } = string.Empty;
    }

}
