using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class EmployeeDto
    {
        public Guid EmpId { get; set; }

        public string EmpNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }

        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }

        public string Position { get; set; }

        public int? remainingLeaveDays { get; set; }

        public string? Status { get; set; }
        public DateOnly Dob { get; set; }
        public DateOnly HireDate { get; set; }
        
        public int? DeptId { get; set; }
        public string FullName => $"{LastName} {FirstName}";
        public string? DepartmentName { get; set; }
        public string? PhotoUrl { get; set; }

        public string? CitizenIdNumber { get; set; }
        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }

        public string? Email { get; set; }
        public List<EmployeeCertificationDtos> Certifications { get; set; } = new();
    }
    public class EmployeeCreateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }

        public string? PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateOnly Dob { get; set; }
        public DateOnly HireDate { get; set; }
        public string? CitizenIdNumber { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }


    }

    public class EmployeeDetailsDto
    {
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string Position { get; set; }
        public DateOnly? Dob { get; set; }
        public DateOnly? HireDate { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Status { get; set; }
        public int? DeptId { get; set; }

        public Guid? ManagerId { get; set; } // cần có setter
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
        public string? TrainingType { get; set; }
        public List<string> Roles { get; set; } = new();
        public List<string> Groups { get; set; } = new();

        // Thêm danh sách chứng chỉ
        public List<EmployeeCertificationDtos> Certifications { get; set; } = new();
    }
    public class EmployeeUpdateDto
        {
            [Required]
            public Guid Id { get; set; }  // ID của nhân viên để update

            [Required(ErrorMessage = "First name is required")]
            [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last name is required")]
            [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Date of birth is required")]
            [DataType(DataType.Date)]
            public DateTime Dob { get; set; }

            [Required(ErrorMessage = "Gender is required")]
            [RegularExpression("Male|Female|Other", ErrorMessage = "Gender must be Male, Female, or Other")]
            public string Gender { get; set; } 

            public string? PhoneNumber { get; set; }
            public string? Address { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }

        // Optional: nếu muốn edit luôn phòng ban
        public int? DeptId { get; set; }
            [Required, DataType(DataType.Date)]
            public DateTime HireDate { get; set; } 
    }

    public class EmployeedetailDto
    {
        public Guid EmpId { get; set; }
        public string? EmpNo { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public DateOnly? Dob { get; set; }

        public string? PhoneNumber { get; set; }
        public string? Address { get; set; } 
        public string? Gender { get; set; }
        public string? PhotoUrl { get; set; }

        public string? Status { get; set; }
        public string? Deptname { get; set; }

        public string? Email { get; set; }
        public string? Position { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }

        public List<EmployeeCertificationDtos> Certifications { get; set; } = new();

    }
}
