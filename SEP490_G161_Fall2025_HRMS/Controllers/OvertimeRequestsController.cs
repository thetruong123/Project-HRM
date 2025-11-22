using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Repositories;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OvertimeRequestsController : ControllerBase
    {
        private readonly IOvertimeRequestRepository _repository;
        private readonly IOvertimeRecordRepository _overtimeRecordRepository;

        public OvertimeRequestsController(IOvertimeRequestRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Lấy danh sách tất cả yêu cầu tăng ca
        /// </summary>
        [HttpGet("list-overtime-requests")]
        [Authorize]
        public async Task<IActionResult> GetAllOvertimeRequests()
        {
            var requests = await _repository.GetAllAsync();
            return Ok(requests);
        }

        /// <summary>
        /// Gửi yêu cầu tăng ca
        /// <summary>
       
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
                    message = MessageProvider.GetContent("MSG47"), // "Đăng ký tăng ca thành công!" hoặc nội dung từ MessageProvider
                });
            }
            catch (Exception ex)
            {
                // Trả về message gọn gàng, không lộ stack trace
                return BadRequest(new
                {
                    message = ex.Message
                });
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

        // DELETE: api/OvertimeRequests/delete/{id}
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
        /// Duyệt yêu cầu tăng ca
        [HttpPost("approve-overtime-request")]
        [Authorize]
        public async Task<IActionResult> ApproveOvertime([FromBody] OvertimeRequestApproveDto dto)
        {
            // 1️⃣ Duyệt yêu cầu trong bảng request
            await _repository.ApproveAsync(dto);

            // 2️⃣ Lấy thông tin yêu cầu để tạo record
            var request = await _repository.GetByIdAsync(dto.RequestId);

            if (request == null)
                return NotFound(new { message = MessageProvider.GetContent("MSG48") });

            // 3️⃣ Tạo record tương ứng
            var overtimeRecord = new OvertimeRecord
            {
                EmpId = request.EmpId,
                Otdate = request.Otdate,
                Hours = dto.Hours,
                Rate = dto.Rate,
                Amount = dto.Hours * dto.Rate,
                PayrollId = null // sẽ cập nhật sau khi tính lương
            };

            // 4️⃣ Lưu record mới
            await _overtimeRecordRepository.AddAsync(overtimeRecord);

            return Ok(new { message = MessageProvider.GetContent("MSG53") });
        }


        /// Từ chối yêu cầu tăng ca
        [HttpPost("reject-overtime-request")]
        [Authorize]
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
