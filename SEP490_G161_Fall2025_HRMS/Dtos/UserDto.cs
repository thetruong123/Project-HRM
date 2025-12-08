using SEP490_G161_Fall2025_HRMS.Models;
using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class UserDto
    {
        //Optional
        public int UserId { get; set; }

        public string Username { get; set; } 
        public string? Email { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }
        public string RoleName { get; set; }
        public string GroupName { get; set; }

        public Guid? EmpId { get; set; }
    }


    public class ChangePasswordDto
    {

        public int UserId { get; set; }
     
        public string CurrentPassword { get; set; }

       
        public string NewPassword { get; set; } 

    // DTO cho từng User trong danh sách
    public class UserViewDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string? Email { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Thông tin từ bảng Employee & Department
        public string? EmpNo { get; set; } // Thay vì EmpId
        public string? DepartmentName { get; set; }

        // Danh sách Role và Group (trả về list string cho nhẹ)
        public List<string> Roles { get; set; } = new List<string>();
        public List<string> Groups { get; set; } = new List<string>();
    }
    // DTO trả về kết quả phân trang
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    }
    }
}
