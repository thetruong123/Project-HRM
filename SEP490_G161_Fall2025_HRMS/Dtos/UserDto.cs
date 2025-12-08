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
    }
}
