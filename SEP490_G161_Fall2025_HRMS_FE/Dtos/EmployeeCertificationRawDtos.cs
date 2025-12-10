namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class EmployeeCertificationRawDtos
    {
    }

    public class EmployeeCertificationRawResponseDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public Guid? ReviewerId { get; set; }

        public int? TargetCertificationId { get; set; }

        // Raw fields
        public string CertificationName { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string IssuingOrganization { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
        public string? CredentialUrl { get; set; }

        // Info fields
        public string Action { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Status { get; set; }
        public string? ReviewComment { get; set; }
        public bool IsLocked { get; set; }

        // Extra fields for FE
        public string EmployeeNo { get; set; } = null!;
        public string? ReviewerName { get; set; }
    }
}
