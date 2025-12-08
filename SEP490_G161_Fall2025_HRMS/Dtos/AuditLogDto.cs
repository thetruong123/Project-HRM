namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class AuditLogDto
    {
        public long Id { get; set; }
        public DateTime Timestamp { get; set; }

        // Thông tin hành động
        public string Action { get; set; }
        public string TableName { get; set; }
        public string EntityId { get; set; }

        // Thông tin người dùng (Đã làm phẳng)
        public string? UserName { get; set; } // Tên đăng nhập
        public string? UserEmail { get; set; } // Email nhân viên

        // Chi tiết dữ liệu
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? AffectedColumns { get; set; }

        // Thông tin truy vết
        public string? IpAddress { get; set; }
    }
}
