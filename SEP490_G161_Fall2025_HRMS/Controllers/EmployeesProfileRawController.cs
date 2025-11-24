using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesProfileRawController : ControllerBase
    {
        private readonly IEmployeeRawRepository _repo;
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeesProfileRawController(IEmployeeRawRepository repo, IEmployeeRepository employeeRepository)
        {
            _repo = repo;
            _employeeRepository = employeeRepository;
        }

        // ============================
        // 1. Nhân viên tạo hồ sơ raw
        // ============================
        [HttpPost("create")]
        public async Task<IActionResult> Create( [FromBody] EmployeeProfileRawCreateDto dto)
        {
            var created = await _repo.CreateAsync(dto);
            return Ok(created);
        }


        // ============================
        // 2. Nhân viên xem hồ sơ của chính mình
        // ============================
        [HttpGet("my-profile")]
        [Authorize]
        public async Task<IActionResult> GetMyProfile()
        {
            Guid empId = Guid.Parse(User.FindFirst("EmpId").Value);
            var profile = await _repo.GetByEmpIdAsync(empId);

            if (profile == null) return NotFound("No profile found");
            return Ok(profile);
        }

        // ============================
        // 3. Reviewer/Admin xem 1 hồ sơ theo ID
        // ============================
        [HttpGet("{id}")]
       
        public async Task<IActionResult> GetById(int id)
        {
            var raw = await _repo.GetByIdAsync(id);
            if (raw == null) return NotFound("Profile not found");

            return Ok(raw);
        }

        // ============================
        // 4. Reviewer duyệt hồ sơ
        // ============================
        [HttpPut("review/{id}")]
        public async Task<IActionResult> Review(int id, [FromBody] EmployeeProfileReviewDto dto)
        {
            if (dto.Status != "Approved" && dto.Status != "Rejected")
                return BadRequest("Invalid status");

            if (dto.ReviewierId == null || dto.ReviewierId == Guid.Empty)
                return BadRequest("ReviewerId is required");

            await _repo.ReviewAsync(id, dto.ReviewierId.Value, dto.Status, dto.Comment);

            return Ok("Reviewed successfully");
        }


        // ============================
        // 5. Lock
        // ============================
        [HttpPut("lock/{id}")]
        [Authorize(Policy = "Perm-Profile-Review")]
        public async Task<IActionResult> Lock(int id)
        {
            await _repo.LockAsync(id);
            return Ok("Locked");
        }

        // ============================
        // 6. Unlock
        // ============================
        [HttpPut("unlock/{id}")]
        [Authorize(Policy = "Perm-Profile-Review")]
        public async Task<IActionResult> Unlock(int id)
        {
            await _repo.UnlockAsync(id);
            return Ok("Unlocked");
        }

        // ============================
        // 7. Lấy danh sách pending để reviewer xem
        // ============================
        [HttpGet("pending")]
       
        public async Task<IActionResult> GetPending()
        {
            var list = await _repo.GetPendingAsync();
            return Ok(list);
        }

        // ============================
        // 8. Xoá hồ sơ
        // ============================
        [HttpDelete("{id}")]
        [Authorize(Policy = "Perm-Profile-Review")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return Ok("Deleted");
        }
    }
}
