namespace SEP490_G161_Fall2025_HRMS.Interfaces.IServices
{
    public interface IAuditLogService
    {
        Task LogAsync(string action, string tableName = "", string entityId = "", object? newData = null, string? oldData = null, int? specificUserId = null);
    }
}
