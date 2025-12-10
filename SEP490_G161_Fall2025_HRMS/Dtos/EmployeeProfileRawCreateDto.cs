namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class EmployeeProfileRawCreateDto
    {
        public Guid EmpId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }
    }
    public class  EmployeeProfileRawUpdateDto
    {
        // Raw profile fields
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }
    }

    public class EmployeeProfileReviewDto
    {
        public Guid? ReviewerId { get; set; }
        public string Status { get; set; } = null!; // "Approved" | "Rejected"
        public string? Comment { get; set; }
    }
    public class EmployeeProfileRawResponseDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public Guid? ReviewerId { get; set; }

        // Raw profile fields
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string EmpCode { get; set; } = null!;
        public DateOnly? Dob { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }

        // Info fields
        public string? Status { get; set; }
        public string? ReviewComment { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsLocked { get; set; }
        public string? EmployeeNo { get; set; }
        public string? ReviewerName { get; set; }
        public string? FullName { get; set; }

        // Optional: Relationship object
        public EmployeeSimpleDto Emp { get; set; } = null!;
        public EmployeeSimpleDto? Reviewer { get; set; }


    }
    public class EmployeeSimpleDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }

    public class EmployeeProfileRawDto
    {
        // Basic employee info
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }

        public string ReviewerName { get; set; }
        // Status info
        public string? Status { get; set; }
        public string? ReviewComment { get; set; }

        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsLocked { get; set; }

        // From Employee entity
        public string? EmployeeNo { get; set; }
        public string? FullName => $"{LastName} {FirstName}";
    }
   


}
