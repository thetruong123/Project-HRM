namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class EmployeeRaw
    {
        public int Id { get; set; }
        public string? EmpNo { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Gender { get; set; }
        public string? CitizenIdNumber { get; set; } // CCCD
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; } // email liên hệ,k phải mail công ty\
        public int? DeptId { get; set; }
    }
}
