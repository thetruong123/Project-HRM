namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class EmployeeCertification
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string CertificationName { get; set; } = null!;
        public string Type { get; set; } // "Degree" - "Certificate" - "Experience" - "Award"  - "Other"
        public string IssuingOrganization { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
        public string? CredentialUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Employee Emp { get; set; } = null!;

    }
}
