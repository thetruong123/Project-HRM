using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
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
        public async Task<PagedResult<AuditLog>> GetLogsAsync(DateTime date, string? action, int pageIndex, int pageSize)
        {
            var startDate = date.Date;
            var endDate = date.Date.AddDays(1).AddTicks(-1);

            // 1. Khởi tạo Query cơ bản (Lọc theo ngày trước)
            var query = _context.AuditLogs
                .Include(x => x.User)
                .Where(x => x.Timestamp >= startDate && x.Timestamp <= endDate)
                .AsQueryable();

            // 2. Xử lý Filter Action
            if (!string.IsNullOrEmpty(action))
            {
                if (action == "Others")
                {
                    // Nếu chọn "Khác" -> Lấy những cái KHÔNG phải là chuẩn
                    string[] standardActions = { "Create", "Update", "Delete", "Login" };
                    query = query.Where(x => !standardActions.Contains(x.Action));
                }
                else
                {
                    // Lấy đúng Action được chọn
                    query = query.Where(x => x.Action == action);
                }
            }

            // 3. Đếm tổng số bản ghi (Quan trọng để tính số trang)
            int totalCount = await query.CountAsync();

            // 4. Phân trang (Skip & Take) và Lấy dữ liệu
            var items = await query
                .OrderByDescending(x => x.Timestamp)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 5. Trả về kết quả
            return new PagedResult<AuditLog>
            {
                Items = items,
                TotalCount = totalCount, // Gán vào biến TotalCount của m
                PageIndex = pageIndex,
                PageSize = pageSize
                // TotalPages nó tự tính (do m viết getter => rồi)
            };
        }
    }
}
