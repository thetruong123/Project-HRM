namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class EmployeeCertificationDtos
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpName { get; set; } = "";      // Tên nhân viên
        public string CertificationName { get; set; } = "";
        public string Type { get; set; } = "";
        public string IssuingOrganization { get; set; } = "";
        public DateOnly IssueDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public string? Description { get; set; }
        public string? CredentialUrl { get; set; }     // Link chứng chỉ
        public string? ThumbnailUrl { get; set; }      // ✅ thêm thumbnail URL
        public DateTime CreatedAt { get; set; }
    }
}
