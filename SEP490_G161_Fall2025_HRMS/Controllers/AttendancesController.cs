using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendancesController : ControllerBase
    {
        private readonly IAttendanceRepository _repo;

        public AttendancesController(IAttendanceRepository repo)
        {
            _repo = repo;
        }
        [Authorize(Policy = "Per-Attendances-Checker")]
        [HttpPost("save-attendance")]
        public async Task<IActionResult> SaveAttendance([FromBody] SaveAttendanceDto dto)
        {
            if (!ModelState.IsValid)
            {
                // Logic xử lý lỗi validation giữ nguyên như cũ
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            const float MAX_ALLOWED_WORK_UNIT = 4.0f;

            // Check range số
            if (dto.WorkUnit < 0 || dto.WorkUnit > MAX_ALLOWED_WORK_UNIT)
            {
                return BadRequest($"Số công không hợp lệ. Phải từ 0 đến {MAX_ALLOWED_WORK_UNIT}.");
            }
            try
            {
                var checkerId = GetEmpId(); // Lấy ID người đang đăng nhập

                // Gọi hàm SaveWorkUnit mới trong Repository
                var result = await _repo.SaveWorkUnit(
                    checkerId,
                    dto.TargetEmpId,
                    dto.Date,
                    dto.WorkUnit,
                    dto.Symbol,
                    dto.Reason
                );

                if (result.Success)
                    return Ok(result);
                else
                    return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Policy = "Per-Attendances-View")]
        [HttpGet("monthly-summary")]
        public async Task<IActionResult> GetMonthlySummary([FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                var empId = GetEmpId();
                var result = await _repo.GetMonthlySummary(empId, month, year);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Policy = "Per-Attendances-Checker")]
        [HttpGet("daily-attendances")]
        public async Task<IActionResult> GetDailyAttendances([FromQuery] int day, [FromQuery] int month, [FromQuery] int year)
        {
            var empId = GetEmpId(); // Lấy EmpId của người dùng đăng nhập (từ JWT token)

            // Tạo đối tượng DateOnly từ các tham số
            DateOnly selectedDate;
            try
            {
                selectedDate = new DateOnly(year, month, day);
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest("Invalid date provided.");
            }

            var result = await _repo.GetDailyAttendancesByDepartment(empId, selectedDate);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("get-attendances-by-empId")]
        public async Task<IActionResult> GetAttendancesByEmpId([FromQuery] int month, [FromQuery] int year)
        {
            var empId = GetEmpId(); // Lấy EmpId của người dùng đăng nhập (từ JWT token)
            var result = await _repo.GetAttendanceByEmpId(empId, month, year);
            return Ok(result);
        }
        [Authorize]
        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportExcel(int month, int year)
        {
            var empId = GetEmpId();
            var fileBytes = await _repo.ExportMonthlySummaryToExcel(empId, month, year);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BangChamCong_{month}_{year}.xlsx");
        }
        //========Private Function=================//
        private Guid GetEmpId()
        {
            var empIdString = User.FindFirst("EmpId")?.Value;
            if (!string.IsNullOrEmpty(empIdString) && Guid.TryParse(empIdString, out var empId))
                return empId;

            // Nếu là admin hoặc không có EmpId
            if (User.IsInRole("Admin"))
                return Guid.Parse("00000000-0000-0000-0000-000000000001");

            throw new Exception("EmpId not found for non-admin user.");
        }
    }
}
