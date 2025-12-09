using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Helpers;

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
        [HttpGet("my-profile-request")]
        //[Authorize]
        public async Task<IActionResult> GetMyProfile(Guid empId)
        {
            
            var profile = await _repo.GetByEmpIdAsync(empId);

            if (profile == null) return NotFound(MessageProvider.GetContent("MSG113"));
            return Ok(profile);
        }

        // ============================
        // 3. Reviewer/Admin xem 1 hồ sơ theo ID
        // ============================
 

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var raw = await _repo.GetByIdAsync(id);
            if (raw == null) return NotFound(MessageProvider.GetContent("MSG113"));

            var dto = new EmployeeProfileRawResponseDto
            {
                Id = raw.Id,
                FirstName = raw.FirstName,
                LastName = raw.LastName,
                Dob = raw.Dob,
                CitizenIdNumber = raw.CitizenIdNumber,
                Address = raw.Address,
                PhoneNumber = raw.PhoneNumber,
                Email = raw.Email,
                Gender = raw.Gender,
                Status = raw.Status,
                ReviewComment = raw.ReviewComment,
                CreatedAt = raw.CreatedAt,
                UpdatedAt = raw.UpdatedAt,
                IsLocked = raw.IsLocked,

                NativePlace = raw.NativePlace,
                Ethnicity = raw.Ethnicity,
                EducationLevel = raw.EducationLevel,
                Major = raw.Major,
                Religion = raw.Religion,
                TrainingType = raw.TrainingType,
                HealthStatus = raw.HealthStatus,

                EmpId = raw.Emp.EmpId,

                // Extra
                EmployeeNo = raw.Emp.EmpNo,
                ReviewerName = raw.Reviewer?.FirstName + " " + raw.Reviewer?.LastName,
                FullName =  raw.LastName + " " + raw.FirstName
            };

            return Ok(dto);
        }


        // ============================
        // 4. Reviewer duyệt hồ sơ
        // ============================
        [HttpPut("review/{id}")]
        [Authorize(Policy = "Per-EmployeesProfileRaw-Review")]
        public async Task<IActionResult> Review(int id, [FromBody] EmployeeProfileReviewDto dto)
        {
            if (dto.Status != "Approved" && dto.Status != "Rejected")
                return BadRequest(MessageProvider.GetContent("MSG118"));

            if (dto.ReviewerId == null || dto.ReviewerId == Guid.Empty)
                return BadRequest(MessageProvider.GetContent("MSG113"));

            await _repo.ReviewAsync(id, dto.ReviewerId.Value, dto.Status, dto.Comment);

            return Ok(MessageProvider.GetContent("MSG114"));
        }


        

        // ============================
        // 7. Lấy danh sách pending để reviewer xem
        // ============================
        [HttpGet("pending")]
        [Authorize(Policy = "Per-EmployeesProfileRaw-Review")]
        public async Task<IActionResult> GetPending()
        {
            var list = await _repo.GetPendingAsync();
            return Ok(list);
        }

        // ============================
        // 8. Xoá hồ sơ
        // ============================
        [HttpDelete("{id}")]
        //[Authorize(Policy = "Per-EmployeesProfileRaw-Review")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return Ok("Deleted");
        }

        // ============================
        // 9. Nhân viên cập nhật lại yêu cầu
        // ============================
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeProfileRawUpdateDto dto)
        {
            var exist = await _repo.GetByIdAsync(id);
            if (exist == null)
                return NotFound(MessageProvider.GetContent("MSG113"));

            if (exist.Status != "Pending")
                return BadRequest(MessageProvider.GetContent("MSG117"));

            var updated = await _repo.UpdateAsync(id, dto);

            if (!updated)
                return BadRequest(MessageProvider.GetContent("MSG116"));

            return Ok(MessageProvider.GetContent("MSG115"));
        }

    }
}
