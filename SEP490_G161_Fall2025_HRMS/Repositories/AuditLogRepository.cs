using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly HrmContext _context;
        public AuditLogRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<AuditLog>> GetLogsByDateAsync(DateTime date)
        {
            // 1. Lấy ngày bắt đầu và kết thúc của ngày được chọn (00:00:00 -> 23:59:59)
            var startDate = date.Date;
            var endDate = date.Date.AddDays(1).AddTicks(-1);

            // 2. Query
            var logs = await _context.AuditLogs
                .Include(x => x.User) // JOIN sang bảng User để lấy Email, UserName
                .Where(x => x.Timestamp >= startDate && x.Timestamp <= endDate)
                .OrderByDescending(x => x.Timestamp) // Mới nhất lên đầu
                .ToListAsync();

            return logs;
        }
    }
}
