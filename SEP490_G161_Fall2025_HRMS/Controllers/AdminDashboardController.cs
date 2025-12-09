using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   [Authorize(Policy = ("Per-AdminDashboard-View"))] 
    public class AdminDashboardController : ControllerBase
    {
        private readonly IAdminDashboardRepository _dashboardRepo;

        public AdminDashboardController(IAdminDashboardRepository dashboardRepo)
        {
            _dashboardRepo = dashboardRepo;
        }

        // 🔹 1️⃣ Thống kê tổng hợp
        [HttpGet("stats")]
        
        public async Task<IActionResult> GetStats()
        {
            var totalEmployees = await _dashboardRepo.GetTotalEmployeesAsync();
            var onLeave = await _dashboardRepo.GetOnLeaveAsync();
            var newHires = await _dashboardRepo.GetNewHiresAsync();
            var totalDepartments = await _dashboardRepo.GetTotalDepartmentsAsync();
            var lateReports = await _dashboardRepo.GetLateAttendanceAsync();

            return Ok(new
            {
                totalEmployees,
                onLeave,
                newHires,
                totalDepartments,
                lateReports
            });
        }

        // 🔹 2️⃣ Top 5 nhân viên nghỉ phép nhiều nhất
        [HttpGet("top-leaves")]
  
        public async Task<IActionResult> GetTopLeaves()
        {
            var data = await _dashboardRepo.GetTopLeaveAsync();
            return Ok(data);
        }

        // 🔹 3️⃣ Cơ cấu nhân sự theo phòng ban
        [HttpGet("departments")]
     
        public async Task<IActionResult> GetDepartments()
        {
            var data = await _dashboardRepo.GetDepartmentStructureAsync();
            return Ok(data);
        }

        // 🔹 4️⃣ Dữ liệu lương theo tháng
        [HttpGet("payroll")]
  
        public async Task<IActionResult> GetPayroll()
        {
            var data = await _dashboardRepo.GetPayrollDataAsync();
            return Ok(data);
        }
    }
}
