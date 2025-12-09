using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.DTOs;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class HelpDeskController : ControllerBase
	{
		private readonly IHelpDeskRepository _helpdeskRepo;

		// ✅ Inject repository qua constructor
		public HelpDeskController(IHelpDeskRepository helpdeskRepo)
		{
			_helpdeskRepo = helpdeskRepo;
		}

		// 🟩 1. Lấy danh sách ticket của 1 nhân viên
		[HttpGet("mytickets/{empId}")]
		public async Task<IActionResult> GetTicketsByEmployee(Guid empId)
		{
			var tickets = await _helpdeskRepo.GetTicketsByEmployeeAsync(empId);
			return Ok(tickets);
		}
        // 🟩 1. Lấy danh sách ticket của 1 nhân viên
        [HttpGet("my-process-ticket/{empId}")]
        public async Task<IActionResult> GetTicketsByIT(Guid empId)
        {
            var tickets = await _helpdeskRepo.GetTicketsByITAsync(empId);
            return Ok(tickets);
        }
        [Authorize(Policy = "Per-HelpDesk-ForITHead")]
        [HttpGet("progress/all")]
        
        public async Task<IActionResult> GetAllProgress()
        {
            try
            {
                var result = await _helpdeskRepo.GetAllProgessAsync();

                if (result == null || !result.Any())
                    return Ok(new
                    {
                        message = MessageProvider.GetContent("MSG136"),
                        data = new List<HelpDeskTicketProgessDto>()
                    });

                return Ok(new
                {
                    
                    data = result
                });
            }
            catch (Exception ex)
            {
                // Log error nếu cần
                return StatusCode(500, new
                {
                    message = MessageProvider.GetContent("MSG00"),
                    error = ex.Message
                });
            }
        }

        // 🟩 2. Lấy chi tiết ticket + log
        [HttpGet("detail/{ticketId}")]
		public async Task<IActionResult> GetTicketDetail(int ticketId)
		{
			var (ticket, logs) = await _helpdeskRepo.GetTicketDetailAsync(ticketId);
			if (ticket == null)
				return NotFound(MessageProvider.GetContent("MSG136"));

			return Ok(new { ticket, logs });
		}

        [HttpPut("rate-ticket/{ticketId}")]
        public async Task<IActionResult> RateTicket(int ticketId, [FromBody] TicketRatingDto ratingDto, Guid empId)
        {
            try
            {
                var result = await _helpdeskRepo.RateTicketAsync(ticketId, ratingDto, empId);
                if (!result)
                    return NotFound(MessageProvider.GetContent("MSG098"));

                return Ok(MessageProvider.GetContent("MSG137"));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {MessageProvider.GetContent("MSG00")}");
            }
        }

        [Authorize(Policy = "Per-HelpDesk-ForITHead")]
        [HttpPut("assign")]
        public async Task<IActionResult> AssignTicket(
            [FromQuery] int ticketId,
            [FromQuery] Guid assigneeId,
            [FromQuery] Guid changedBy)
        {
            if (ticketId <= 0)
                return BadRequest();

            if (assigneeId == Guid.Empty)
                return BadRequest();

            try
            {
                var result = await _helpdeskRepo.AssignTicketAsync(ticketId, assigneeId, changedBy);

                return Ok(new
                {
                    message = result,
                    ticketId,
                    assignedTo = assigneeId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = MessageProvider.GetContent("MSG097"),
                    error = ex.Message
                });
            }
        }

        // 🟩 3. Gửi yêu cầu mới
        [HttpPost("create")]
        public async Task<IActionResult> CreateTicket([FromForm] HelpDeskTicketDto dto)
        {
            var result = await _helpdeskRepo.AddTicketAsync(dto);
            return Ok(result);
        }


        // 🟩 4. Cập nhật trạng thái
        [HttpPut("update-status/{ticketId}")]
        [Authorize(Policy = "Per-HelpDesk-ForIT")]
        public async Task<IActionResult> UpdateTicketStatus(int ticketId, [FromQuery] string status, [FromQuery] string note, [FromQuery] Guid changedBy)
		{
			var result = await _helpdeskRepo.UpdateTicketStatusAsync(ticketId, status, note, changedBy);
			return Ok(result);
		}

        [HttpPut("UpdatePriority")]
        [Authorize(Policy = "Per-HelpDesk-ForITHead")]
        public async Task<IActionResult> UpdatePriority([FromBody] UpdatePriorityDto dto)
        {
            if (dto == null || dto.TicketId <= 0)
                return BadRequest("Dữ liệu không hợp lệ.");

            try
            {
                var result = await _helpdeskRepo.UpdateTicketPriorityAsync(dto.TicketId, dto.NewPriority, dto.ChangedBy);
                return Ok(new { success = true, message = result });
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
