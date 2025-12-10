using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly HrmContext _context;
        private readonly ICurrentUserService _currentUserService;

        public AuditLogService(HrmContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task LogAsync(string action, string tableName = "", string entityId = "", object? newData = null, string? oldData = null, int? specificUserId = null)
        {
            // Lấy UserId: Ưu tiên lấy cái truyền vào (ví dụ lúc Login chưa có Token), 
            // nếu không truyền thì lấy từ Token hiện tại.
            int? userId = specificUserId;
            if (userId == null)
            {
                var strUserId = _currentUserService.UserId;
                if (int.TryParse(strUserId, out int uid))
                {
                    userId = uid;
                }
            }

            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                TableName = tableName,
                EntityId = entityId,
                Timestamp = DateTime.UtcNow.AddHours(7),
                IpAddress = _currentUserService.IpAddress,
                UserAgent = _currentUserService.UserAgent,

                // Serialize object truyền vào thành JSON để lưu
                NewValues = newData != null ? JsonSerializer.Serialize(newData) : null,
                OldValues = oldData // Thường log thủ công ít dùng cái này, nhưng cứ để
            };

            _context.AuditLogs.Add(log);

            // Lưu ý: SaveChangesAsync ở đây sẽ KHÔNG kích hoạt cái vòng lặp vô hạn 
            // vì trong DbContext ta đã có dòng "if (entry.Entity is AuditLog) continue;"
            await _context.SaveChangesAsync();
        }
    }
}
