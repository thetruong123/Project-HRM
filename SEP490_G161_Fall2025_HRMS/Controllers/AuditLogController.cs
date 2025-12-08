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
        [Authorize]
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs([FromQuery] DateTime? date)
        {
            try
            {
                // 1. Nếu không truyền ngày thì mặc định lấy ngày hôm nay
                var queryDate = date ?? DateTime.Now;

                // 2. Gọi Repository lấy dữ liệu
                var logs = await _repository.GetLogsByDateAsync(queryDate);

                // 3. Map từ Entity sang DTO (để làm phẳng dữ liệu User)
                var result = logs.Select(log => new AuditLogDto
                {
                    Id = log.Id,
                    Timestamp = log.Timestamp,
                    Action = log.Action,
                    TableName = log.TableName,
                    EntityId = log.EntityId,

                    // Lấy thông tin User (dùng ?. để tránh lỗi nếu User null)
                    UserName = log.User?.Username?? "Hệ thống / Unknown",
                    UserEmail = log.User?.Email,

                    OldValues = log.OldValues,
                    NewValues = log.NewValues,
                    AffectedColumns = log.AffectedColumns,
                    IpAddress = log.IpAddress
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi Server: " + ex.Message);
            }
        }
    }
}
