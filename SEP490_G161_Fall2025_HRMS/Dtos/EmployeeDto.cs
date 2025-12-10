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
        public string? CitizenIdNumber { get; set; }
        [Required]
        public DateOnly? Dob { get; set; }
        [Required]
        [RegularExpression("^(Male|Female)$", ErrorMessage = "Giới tính chỉ được phép là 'Male' hoặc 'Female'.")]
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Status { get; set; }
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

        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public DateOnly HireDate { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }
    }
    public class EmployeeProfileDto
    {
        public Guid EmpId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Gender { get; set; }
        public int? DeptId { get; set; }
        public string? Status { get; set; }
        public string? DeptName { get; set; }
        public DateOnly? HireDate { get; set; }
        public string? Position { get; set; }
        public string? Email { get; set; }
    }
    public class AddEmployeeFromResumeDto
    {
        [Required(ErrorMessage = "Vui lòng tải lên một file sơ yếu lý lịch.")]
        public IFormFile? File { get; set; } // Đặt tên là File giống tham số cũ

        [Required(ErrorMessage = "ID phòng ban là bắt buộc.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID phòng ban phải lớn hơn 0.")]
        public int DeptId { get; set; }
    }

    public class EmployeeCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string? FirstName { get; set; }
        [Required]
        [MaxLength(100)]
        public string? LastName { get; set; }
        public string? CitizenIdNumber { get; set; }
        [Required]
        public DateOnly? Dob { get; set; }
        [Required]
        [RegularExpression("^(Male|Female)$", ErrorMessage = "Giới tính chỉ được phép là 'Male' hoặc 'Female'.")]
        public string? Gender { get; set; }

        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }

        public DateOnly? HireDate { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }       // Loại hình đào tạo
    }
    public class EmployeeDetailsDto
    {
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }

        public int? remainingLeaveDays { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string Position { get; set; }
        public DateOnly? Dob { get; set; }
        public DateOnly? HireDate { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string Status { get; set; }
        public int? DeptId { get; set; }
        public string FullName => $"{LastName} {FirstName}";
        public string DepartmentName { get; set; }
        public string PhotoUrl { get; set; }
        public string Email { get; set; }
        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }       // Loại hình đào tạo
        public List<string> Roles { get; set; }
        public List<string> Groups { get; set; }
        public List<EmployeeCertificationDtos> Certifications { get; set; } = new List<EmployeeCertificationDtos>();

    }
}
