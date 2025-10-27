using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.DTOs;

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

		// 🟩 2. Lấy chi tiết ticket + log
		[HttpGet("detail/{ticketId}")]
		public async Task<IActionResult> GetTicketDetail(int ticketId)
		{
			var (ticket, logs) = await _helpdeskRepo.GetTicketDetailAsync(ticketId);
			if (ticket == null)
				return NotFound("Không tìm thấy yêu cầu hỗ trợ này.");

			return Ok(new { ticket, logs });
		}

		// 🟩 3. Gửi yêu cầu mới
		[HttpPost("create")]
		public async Task<IActionResult> CreateTicket([FromBody] HelpDeskTicketDto dto)
		{
			var result = await _helpdeskRepo.AddTicketAsync(dto);
			return Ok(result);
		}

		// 🟩 4. Cập nhật trạng thái
		[HttpPut("update-status/{ticketId}")]
		public async Task<IActionResult> UpdateTicketStatus(int ticketId, [FromQuery] string status, [FromQuery] string note, [FromQuery] Guid changedBy)
		{
			var result = await _helpdeskRepo.UpdateTicketStatusAsync(ticketId, status, note, changedBy);
			return Ok(result);
		}
	}
}
