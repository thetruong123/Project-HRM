using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OvertimeRecordController : Controller
    {
        private readonly IOvertimeRecordRepository _overtimeRecordRepository;
        public OvertimeRecordController(IOvertimeRecordRepository overtimeRecordRepository)
        {
            _overtimeRecordRepository = overtimeRecordRepository;
        }

        [HttpGet("by-approver/{approveId}")]
        public async Task<ActionResult<IEnumerable<OvertimeRecordDto>>> GetByApprover(Guid approveId)
        {
            var records = await _overtimeRecordRepository.GetByApprove(approveId);
            return Ok(records);
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<OvertimeRecordDto>>> GetAll()
        {
            var records = await _overtimeRecordRepository.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("today")]
        public async Task<ActionResult<IEnumerable<OvertimeRecordDto>>> GetTodayOvertime()
        {
            var records = await _overtimeRecordRepository.GetTodayOvertimeRecords();
            return Ok(records);
        }

        // Lấy OT theo EmpId
        [HttpGet("by-emp/{empId}")]
        public async Task<ActionResult<IEnumerable<OvertimeRecordDto>>> GetByEmpId(Guid empId)
        {
            var records = await _overtimeRecordRepository.GetByEmpId(empId);
            return Ok(records);
        }

        // Lấy OT hôm nay của 1 nhân viên
        [HttpGet("by-emp/today/{empId}")]
        public async Task<ActionResult<IEnumerable<OvertimeRecordDto>>> GetByEmpIdToday(Guid empId)
        {
            var records = await _overtimeRecordRepository.GetByEmpIdToday(empId);
            return Ok(records);
        }
        [HttpPut("update-rate-amount")]
        [Authorize(Policy = "Per-OvertimeRecord-Update")]
        public async Task<IActionResult> UpdateRateAndAmount([FromBody] UpdateOvertimeRecordDto dto)
        {
            try
            {
                
                var updated = await _overtimeRecordRepository.UpdateRateAndAmountAsync(dto);
                if (updated == null)
                    return NotFound("Không tìm thấy bản ghi OT.");

                return Ok(updated);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
