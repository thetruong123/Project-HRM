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
        [Authorize]
        [HttpPost("add-work-unit")]
        public async Task<IActionResult> AddWorkUnit([FromBody]AddWorkUnitDtoDto dto)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);

                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            var checkerId = GetEmpId();
            var result = await _repo.AddWorkUnits(checkerId, dto.AttId, dto.WorkUnits, dto.Reason);
            return Ok(result);
        }
        [Authorize]
        [HttpPut("update-work-unit")]
        public async Task<IActionResult> UpdateWorkUnit([FromBody] UpdateWorkUnitDtoDto dto)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);

                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            var checkerId = GetEmpId();
            var result = await _repo.UpdateWorkUnits(checkerId, dto.AttId, dto.WorkUnits, dto.Reason);
            return Ok(result);
        }
        [Authorize]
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
