namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class EmployeeDto
    {
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Position { get; set; }
        public DateOnly Dob { get; set; }
        public DateOnly HireDate { get; set; }
        public string Status { get; set; }
        public int? DeptId { get; set; }
        public string FullName => $"{LastName} {FirstName}";
        public string DepartmentName { get; set; }
        public string PhotoUrl { get; set; }
    }
    public class EmployeeCreateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateOnly Dob { get; set; }
        public DateOnly HireDate { get; set; }
        public string? CitizenIdNumber { get; set; }

    }
    public class EmployeeDetailsDto
    {
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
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
        public List<string> Roles { get; set; }
        public List<string> Groups { get; set; }

    }
}
