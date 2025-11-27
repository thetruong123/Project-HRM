namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class EmployeeCertificationDtos
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpName { get; set; } = null!;
        public string CertificationName { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string IssuingOrganization { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
        public string? CredentialUrl { get; set; }
        public DateTime CreatedAt { get; set; }

    }

    public class AddCertificationRequest
    {
        public Guid EmpId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string CertificationName { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string IssuingOrganization { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
    }
    public class UpdateCertificationRequest
    {
        public string CertificationName { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string IssuingOrganization { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
        public IFormFile? File { get; set; }
    }



}
