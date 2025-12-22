using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Repositories;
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

        // ======================================================
        // Manager: xem đơn trong phòng mình (trừ bản thân, < 3 ngày)
        // ======================================================
        [HttpGet("by-dept-for-manager")]
        [Authorize(Policy = ("Per-Leaves-ForHeadDepart"))]
        public async Task<IActionResult> GetByDepartForManager(
            [FromQuery] int? deptId,
            [FromQuery] Guid? empId)
        {
            var data = await _repo.GetByDepartForManager(deptId, empId);
            return Ok(data);
        }


        // ======================================================
        // Director: xem tất cả đơn > 3 ngày và tất cả đơn của trưởng phòng
        // ======================================================
        [HttpGet("for-director")]
        [Authorize(Policy = ("Per-Leaves-ForDirector"))]
        public async Task<IActionResult> GetForDirector()
        {
            var data = await _repo.GetForDirector();
            return Ok(data);
        }

        [HttpGet("child-head-leaves/{parentDeptId}")]
        [Authorize(Policy = ("Per-Leaves-ForParentDepart"))]
        public async Task<IActionResult> GetLeavesOfChildHeads(int parentDeptId)
        {
            if (parentDeptId <= 0)
                return BadRequest(new { message = "Id phòng cha không hợp lệ." });

            var leaves = await _repo.GetLeavesOfParentDeptAndChildHeads(parentDeptId);

            return Ok(leaves);
        }

        [HttpGet("by-emp/{empId}")]
        public async Task<IActionResult> GetByEmpId(Guid empId)
        {
            var data = await _repo.GetByEmpId(empId);

            // nếu không có đơn nghỉ nào → vẫn trả 200 để FE hiển thị "chưa có yêu cầu"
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
            try
            {
                if (dto == null)
                    return BadRequest(MessageProvider.GetContent("MSG113"));

                var result = await _repo.AddLeaveAsync(dto);
                if (!result)
                    return StatusCode(500, MessageProvider.GetContent("MSG118"));

                return Ok(new { message = MessageProvider.GetContent("MSG144") });
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

		}

        [HttpPost("approve/{id}")]
        [Authorize(Policy = ("Per-Leaves-Approve"))]
        public async Task<IActionResult> Approve(int id, [FromBody] UpdateLeaveStatusDto dto)
        {
            dto.LeaveId = id;
            var result = await _repo.UpdateLeaveStatusAsync(id, "Approved", dto.ApproverId, null);

            if (!result)
                return NotFound();

            return Ok(new { message = MessageProvider.GetContent("MSG144") });
        }


        [HttpPost("reject/{id}")]
        [Authorize(Policy = ("Per-Leaves-Reject"))]
        public async Task<IActionResult> Reject(int id, [FromBody] UpdateLeaveStatusDto dto)
        {
            dto.LeaveId = id;
            var result = await _repo.UpdateLeaveStatusAsync(id, "Rejected", dto.ApproverId, dto.RejectReason);

            if (!result)
                return NotFound();

            return Ok(new { message = MessageProvider.GetContent("MSG144") });
        }

        [HttpGet("approved/department/{deptId}")]
        public async Task<IActionResult> GetApprovedByDept(int deptId)
        {
            var leaves = await _repo.GetApprovedLeavesByDeptId(deptId);
            return Ok(leaves);
        }

    }
}
