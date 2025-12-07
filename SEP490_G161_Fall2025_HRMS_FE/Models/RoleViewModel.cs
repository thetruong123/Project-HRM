using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class RoleViewModel
    {
        public int RoleId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        // Danh sách quyền hiện có của Role này (để check box)
        // Nếu Web tách biệt hoàn toàn API, m nên tạo PermissionViewModel, ở đây t dùng dynamic hoặc class tương đương
        public ICollection<PermissionViewModel> Permissions { get; set; } = new List<PermissionViewModel>();
    }
    public class RoleDto
    {
        [Required(ErrorMessage = "Tên chức vụ là bắt buộc")]
        [Display(Name = "Tên chức vụ")]
        public string Name { get; set; } = null!;

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }
    }
    public class RoleUpdateDto
    {
        [Required]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Tên chức vụ là bắt buộc")]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
    public class BulkRoleAssignmentDto
    {
        public int RoleId { get; set; }
        public List<int> UserIds { get; set; } = new List<int>();
    }
}
