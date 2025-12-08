namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class AuditLogViewModel
    {
        public long Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string Action { get; set; }
        public string TableName { get; set; }
        public string EntityId { get; set; }

        // Thông tin user
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }

        // Chi tiết
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? AffectedColumns { get; set; }
        public string? IpAddress { get; set; }
    }
}
