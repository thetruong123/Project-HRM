using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogRepository _repository;

        public AuditLogController(IAuditLogRepository repository)
        {
            _repository = repository;
        }
        [Authorize(Policy = "Per-AuditLog-View")]
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs(
        [FromQuery] DateTime? date,
        [FromQuery] string? action,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
        {
            try
            {
                var queryDate = date ?? DateTime.UtcNow.AddHours(7);

                // 1. Gọi Repo lấy dữ liệu phân trang (dạng Entity)
                var pagedData = await _repository.GetLogsAsync(queryDate, action, pageIndex, pageSize);

                // 2. Map từ Entity sang DTO
                var dtoItems = pagedData.Items.Select(log => new AuditLogDto
                {
                    Id = log.Id,
                    Timestamp = log.Timestamp,
                    Action = log.Action,
                    TableName = log.TableName,
                    EntityId = log.EntityId,

                    UserName = log.User?.Username ?? "Hệ thống / Unknown",
                    UserEmail = log.User?.Email,

                    OldValues = log.OldValues,
                    NewValues = log.NewValues,
                    AffectedColumns = log.AffectedColumns,
                    IpAddress = log.IpAddress
                }).ToList();

                // 3. Đóng gói lại vào PagedResult<AuditLogDto> để trả về
                var result = new PagedResult<AuditLogDto>
                {
                    Items = dtoItems,
                    TotalCount = pagedData.TotalCount,
                    PageIndex = pagedData.PageIndex,
                    PageSize = pagedData.PageSize
                    // TotalPages sẽ tự tính
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi Server: " + ex.Message);
            }
        }
    }
}
