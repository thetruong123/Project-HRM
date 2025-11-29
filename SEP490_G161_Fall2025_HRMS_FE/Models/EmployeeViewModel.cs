namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class EmployeeViewModel
    {
        public Guid empId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime Dob { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int? DeptId { get; set; }
        public DateTime HireDate { get; set; }

        public string? PhotoUrl { get; set; }
        public string FullName => $"{LastName} {FirstName}";
    }

}
