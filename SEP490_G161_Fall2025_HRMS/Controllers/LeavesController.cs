using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class LeavesController : ControllerBase
	{
		private readonly ILeaveRepository _repo;

		public LeavesController(ILeaveRepository repo)
		{
			_repo = repo;
		}

		[HttpGet("get-all")]
		public async Task<IActionResult> GetAll()
		{
			var data = await _repo.GetAllAsync();
			return Ok(data);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var leave = await _repo.GetByIdAsync(id);
			if (leave == null)
				return NotFound();

			return Ok(leave);
		}

		[HttpPost("create")]
		public async Task<IActionResult> Create([FromBody] CreateLeaveDto dto)
		{
			if (dto == null)
				return BadRequest("Invalid leave request data.");

			var result = await _repo.AddLeaveAsync(dto);
			if (!result)
				return StatusCode(500, "Failed to create leave request.");

			return Ok(new { message = "Leave request created successfully." });
		}

		[HttpPost("approve/{id}")]
		public async Task<IActionResult> Approve(int id, [FromBody] UpdateLeaveStatusDto dto)
		{
			dto.LeaveId = id;
			dto.Status = "Approved";
			var result = await _repo.UpdateLeaveStatusAsync(dto);

			if (!result)
				return NotFound();

			return Ok(new { message = "Leave request approved successfully." });
		}

		[HttpPost("reject/{id}")]
		public async Task<IActionResult> Reject(int id, [FromBody] UpdateLeaveStatusDto dto)
		{
			dto.LeaveId = id;
			dto.Status = "Rejected";
			var result = await _repo.UpdateLeaveStatusAsync(dto);

			if (!result)
				return NotFound();

			return Ok(new { message = "Leave request rejected successfully." });
		}
	}
}
