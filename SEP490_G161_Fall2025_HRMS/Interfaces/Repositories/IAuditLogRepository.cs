using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;


namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IAuditLogRepository
    {
        Task<PagedResult<AuditLog>> GetLogsAsync(DateTime date, string? action, int pageIndex, int pageSize);
    }
}
