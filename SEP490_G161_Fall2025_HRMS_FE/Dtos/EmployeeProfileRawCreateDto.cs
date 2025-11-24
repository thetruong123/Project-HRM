namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class EmployeeProfileRawCreateDto
    {
        public Guid EmpId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Gender { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
    }
    public class EmployeeProfileRawDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? CitizenIdNumber { get; set; }

        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class EmployeeProfileRawResponseDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public Guid? ReviewerId { get; set; }

        // Raw profile fields
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string EmpCode { get; set; } 
        public DateOnly? Dob { get; set; }
        public string? CitizenIdNumber { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }

        // Info fields
        public string? Status { get; set; }
        public string? ReviewComment { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsLocked { get; set; }

        
    }

}
