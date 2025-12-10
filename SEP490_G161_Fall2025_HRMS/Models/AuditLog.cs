using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class AuditLog
{
    [Key]
    public long Id { get; set; }

    public int? UserId { get; set; }
    // 3. Loại tác vụ: "Create", "Update", "Delete", "Login"...
    [MaxLength(50)]
    public string Action { get; set; } = null!;
    // 4. Tên bảng bị tác động (VD: "Employees", "Contracts")
    [MaxLength(100)]
    public string TableName { get; set; } = null!;

    // 5. Khóa chính của dòng dữ liệu bị tác động (Lưu string để cover cả Int, Guid)
    [MaxLength(100)]
    public string EntityId { get; set; } = null!;
    // 6. Dữ liệu cũ (Dạng JSON) - Dùng cho Update/Delete
    public string? OldValues { get; set; }

    // 7. Dữ liệu mới (Dạng JSON) - Dùng cho Create/Update
    public string? NewValues { get; set; }
    // 8. Danh sách các cột bị thay đổi (VD: "Salary, JobTitle")
    public string? AffectedColumns { get; set; }
    // 9. Thông tin truy vết
    [MaxLength(50)]
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; } // Trình duyệt, thiết bị

    // 10. Thời gian ghi log
    public DateTime Timestamp { get; set; } = DateTime.UtcNow.AddHours(7);
    // Relationship
    [ForeignKey("UserId")]
    public virtual User? User { get; set; }
}
