using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class EmployeeDto
    {
        [Required]
        [MaxLength(100)]
        public string? FirstName { get; set; }
        [Required]
        [MaxLength(100)]
        public string? LastName { get; set; }
        [Required]
        public DateOnly? Dob { get; set; }
        [Required]
        [RegularExpression("^(Male|Female)$", ErrorMessage = "Giới tính chỉ được phép là 'Male' hoặc 'Female'.")]
        public string? Gender { get; set; }
        [Required]
        public int DeptId { get; set; }
        public DateOnly? HireDate { get; set; }
    }
    public class EmployeeUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string? FirstName { get; set; }
        [Required]
        [MaxLength(100)]
        public string? LastName { get; set; }
        [Required]
        public DateOnly? Dob { get; set; }
        [Required]
        [RegularExpression("^(Male|Female)$", ErrorMessage = "Giới tính chỉ được phép là 'Male' hoặc 'Female'.")]
        public string? Gender { get; set; }
    }
}
