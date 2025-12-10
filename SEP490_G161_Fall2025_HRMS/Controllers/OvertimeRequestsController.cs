using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class OvertimeRequestsController : ControllerBase
	{
		private readonly IOvertimeRequestRepository _repository;
		private readonly IOvertimeRecordRepository _overtimeRecordRepository;

		// 👇 ĐÃ SỬA: Phải inject cả IOvertimeRecordRepository vào đây
		public OvertimeRequestsController(
			IOvertimeRequestRepository repository,
			IOvertimeRecordRepository overtimeRecordRepository)
		{
			_repository = repository;
			_overtimeRecordRepository = overtimeRecordRepository;
		}
        [HttpGet("by-dept-head")]
        [Authorize(Policy = "Per-OvertimeRequests-ForHeadDepart")]
        public async Task<ActionResult<IEnumerable<OvertimeRequestResponseDto>>> GetByDeptHead(Guid currentEmpId)
        {
            
            try
            {
                var requests = await _repository.GetRequestsByDeptHead(currentEmpId);
                return Ok(requests);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpGet("by-parent-dept-head/{departId}")]
        [Authorize(Policy = "Per-OvertimeRequests-ForParentDepart")]
        public async Task<ActionResult<IEnumerable<OvertimeRequestResponseDto>>> GetByParentDeptHead(int departId, Guid currentEmpId)
        {
           
            var requests = await _repository.GetRequestsByParentDeptHead(departId, currentEmpId);
            return Ok(requests);
        }

        [HttpGet("for-director")]
        [Authorize(Policy = "Per-OvertimeRequests-ForDirector")]
        public async Task<ActionResult<IEnumerable<OvertimeRequestResponseDto>>> GetForDirector()
        {
            var requests = await _repository.GetRequestsForDirector();
            return Ok(requests);
        }


        /// <summary>
        /// Gửi yêu cầu tăng ca (Nhân viên gửi)
        /// </summary>
        [HttpPost("add-overtime-request")]
		[Authorize]
		public async Task<IActionResult> AddOvertimeRequest([FromBody] OvertimeRequestCreateDto dto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			try
			{
				await _repository.AddAsync(dto);

				return Ok(new
				{
					message = MessageProvider.GetContent("MSG47"), // "Đăng ký thành công"
				});
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("update/{id}")]
		[Authorize]
		public async Task<IActionResult> Update(int id, [FromBody] OvertimeRequestCreateDto dto)
		{
			if (!ModelState.IsValid) return BadRequest(ModelState);

			try
			{
				await _repository.UpdateAsync(id, dto);
				return Ok(new { message = MessageProvider.GetContent("MSG53") });
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpDelete("delete/{id}")]
		[Authorize]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				await _repository.DeleteAsync(id);
				return Ok(new { message = MessageProvider.GetContent("MSG53") });
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		/// <summary>
		/// CHỨC NĂNG A: Manager duyệt yêu cầu -> Tự động tạo Record
		/// </summary>
		[HttpPost("approve-overtime-request")]
        [Authorize(Policy = "Per-OvertimeRequests-Approve")]
        public async Task<IActionResult> ApproveOvertime([FromBody] OvertimeRequestApproveDto dto)
		{
			try
			{
				// 1️⃣ Duyệt yêu cầu trong bảng request (Update Status)
				await _repository.ApproveAsync(dto);

				// 2️⃣ Lấy lại thông tin request gốc để lấy EmpId và OtDate
				var request = await _repository.GetByIdAsync(dto.RequestId);

				if (request == null)
					return NotFound(new { message = MessageProvider.GetContent("MSG48") });

				

				// 4️⃣ Lưu record mới
				

				return Ok(new { message = "Duyệt yêu cầu thành công và đã ghi nhận công." });
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		/// <summary>
		/// CHỨC NĂNG B: Manager tạo tăng ca "chay" (Không cần Request)
		/// </summary>
		[HttpPost("create-manual-record")]
		[Authorize]
		public async Task<IActionResult> CreateManualRecord([FromBody] AddOvertimeRecord dto)
		{
			// Kiểm tra validate (vd: giờ < 0, rate < 0)
			if (!ModelState.IsValid) return BadRequest(ModelState);

			try
			{
				// Tạo thẳng vào bảng Record
				var newRecord = new AddOvertimeRecord
				{
					EmpId = dto.EmpId,
					Otdate = dto.Otdate,
					Hours = dto.Hours,
					Rate = dto.Rate,
                    ApproveId = dto.ApproveId
                };

				await _overtimeRecordRepository.AddAsync(newRecord);

				return Ok(new { message = "Đã tạo bản ghi tăng ca thành công (Manual)." });
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = "Lỗi khi tạo bản ghi: " + ex.Message });
			}
		}

		/// <summary>
		/// Từ chối yêu cầu tăng ca
		/// </summary>
		[HttpPost("reject-overtime-request")]
        [Authorize(Policy = "Per-OvertimeRequests-Reject")]
        public async Task<IActionResult> RejectOvertime([FromBody] OvertimeRequestRejectDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.RejectReason))
				return BadRequest(new { message = MessageProvider.GetContent("MSG54") });

			await _repository.RejectAsync(dto);
			return Ok(new { message = MessageProvider.GetContent("MSG52") });
		}

		/// <summary>
		/// Lấy danh sách yêu cầu tăng ca theo EmployeeId
		/// </summary>
		[HttpGet("by-employee/{empId}")]
		public async Task<IActionResult> GetOvertimeByEmployeeId(Guid empId)
		{
			var requests = await _repository.GetByEmployeeIdAsync(empId);

			if (requests == null || !requests.Any())
			{
				return NotFound(new
				{
					message = MessageProvider.GetContent("MSG104")
				});
			}

			return Ok(requests);
		}
	}
}