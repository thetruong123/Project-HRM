namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class EmployeeCertificationRaw
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public Guid? ReviewerId { get; set; }

        public int? TargetCertificationId { get; set; }
        //==========Raw certification fields==========
        public string CertificationName { get; set; } = null!;
        public string Type { get; set; } // "Degree" - "Certificate" - "Experience" - "Award"  - "Other"
        public string IssuingOrganization { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
        public string? CredentialUrl { get; set; }
        //==========Info fields==========
        public string Action { get; set; } // "Create" - "Update" - "Delete"
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Status { get; set; } // "Pending" - "Approved" - "Rejected"
        public string? ReviewComment { get; set; }
        public bool IsLocked { get; set; } = false;

        public virtual Employee Emp { get; set; } = null!;
        public virtual Employee? Reviewer { get; set; }

        public virtual EmployeeCertification? TargetCertification { get; set; }
    }
}
