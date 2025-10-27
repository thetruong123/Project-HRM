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
    public class EmployeeProfileDto
    {
        public Guid EmpId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Gender { get; set; }
        public int? DeptId { get; set; }
        public string? DeptName { get; set; }
        public DateOnly? HireDate { get; set; }
        public string? Position { get; set; }
        public string? Email { get; set; }
    }
}
