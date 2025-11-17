using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;


namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIServicesController : ControllerBase
    {
        private readonly IEmployeeRepository _service;
        public AIServicesController(IEmployeeRepository service)
        {
            _service = service;
        }
        [HttpGet("list-users-profile")]
        public async Task<IActionResult> GetListUsersProfile()
        {
            var profiles = await _service.GetAllEmpProfiles();
            return Ok(profiles);
        }
        [HttpGet("get-user-profile/{empId}")]
        public async Task<IActionResult> GetUserProfileById([FromRoute] Guid empId)
        {
            var profile = await _service.GetEmpProfileById(empId);
            if (profile == null)
            {
                return NotFound();
            }
            return Ok(profile);
        }
        [HttpGet("attendance-by-day/{day}")]
        public async Task<IActionResult> GetAttendanceByDay([FromRoute] DateTime day)
        {
            var attendanceList = await _service.GetAttendanceListByDay(day);
            return Ok(attendanceList);
        }
        [HttpGet("attendance-list-by-emp")]
        public async Task<IActionResult> GetAttendanceListByEmp([FromQuery] Guid empId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            var attendanceList = await _service.GetEmpAttendanceListBy(empId, fromDate, toDate);
            return Ok(attendanceList);
        }
    }
}
