namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class EmployeeProfileRaw
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public Guid? ReviewerId { get; set; }
        
       
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        //=========Info fields=========
        public string? Status { get; set; } // "Pending" - "Approved" - "Rejected"
        public string? ReviewComment { get; set; }
        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? EducationLevel { get; set; }     // Trình độ học vấn
        public string? HealthStatus { get; set; }       // Tình trạng sức khỏe
        public string? Religion { get; set; }           // Tôn giáo
        public string? Major { get; set; }              // Chuyên môn
        public string? TrainingType { get; set; }       // Loại hình đào tạo
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsLocked { get; set; } = false;

        public virtual Employee Emp { get; set; } = null!;
        public virtual Employee? Reviewer { get; set; }

    }
}
