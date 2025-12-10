using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using System.Runtime.InteropServices;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkUnitController : ControllerBase
    {
        private readonly IEmployeeSummaryWorkUnitsRepository _service;
        private readonly IDepartmentSummaryWorkUnitsRepository _deptService;

        public WorkUnitController(IEmployeeSummaryWorkUnitsRepository service, IDepartmentSummaryWorkUnitsRepository deptService)
        {
            _service = service;
            _deptService = deptService;
        }
        //=========Manager APIs =============//
        [Authorize(Policy = "Per-WorkUnit-Create")]
        [HttpPost("create-summary")]
        public async Task<IActionResult> CreateSummary(int month, int? year)
        {
            var empId =  GetEmpId();
            var result = await _service.CreateSummary(empId, month, year);
            return Ok(result);
        }
        [Authorize(Policy = "Per-WorkUnit-View")]
        [HttpGet("get-all-summary")]
        public async Task<IActionResult> GetAllSummary([FromQuery] GetSummaryRequestDto request)
        {
            var empId = GetEmpId();
            // Gọi service với DTO mới
            var result = await _service.GetAllSummary(empId, request);
            return Ok(result);
        }
        [Authorize(Policy = "Per-WorkUnit-Update")]
        [HttpPost("approve-emp-summary")]
        public async Task<IActionResult> ApproveEmpSummary([FromForm] int empSumId, [FromForm] bool isAprove)
        {
            var empId =  GetEmpId();

            var result = await _service.ApproveEmpSummary(empId, empSumId, isAprove);
            return Ok(result);
        }
        [Authorize(Policy = "Per-WorkUnit-Update")]
        [HttpPost("send-to-director")]
        public async Task<IActionResult> SendToDirector([FromForm] int month, [FromForm] int? year)
        {
            var empId =  GetEmpId();
            var result = await _service.SendSummaryToDirector(empId, month, year);
            return Ok(result);
        }
        //=========Director APIs =============//
        [Authorize(Policy= "Per-WorkUnit-Admin")]
        [HttpGet("get-dept-summary")]
        public async Task<IActionResult> GetDeptSummary([FromQuery] int? month, [FromQuery] int? year)
        {
            var empId =  GetEmpId();
            var result = await _deptService.GetAllSummary(empId, month, year);
            return Ok(result);
        }
        [Authorize(Policy = "Per-WorkUnit-Admin")]
        [HttpPost("approve-dept-summary")]
        public async Task<IActionResult> ApproveDeptSummary([FromForm] int deptSumId, [FromForm] bool isAprove)
        {
            var empId =  GetEmpId();
            var result = await _deptService.ApproveDeptSummary(empId, deptSumId, isAprove);
            return Ok(result);
        }

        [Authorize(Policy = "Per-WorkUnit-Admin")]
        [HttpPost("lock-dept-summary")]
        public async Task<IActionResult> LockDeptSummary([FromForm] int deptSumId, [FromForm] bool isLock)
        {
            var empId =  GetEmpId();
            var result = await _deptService.LockDeptSummary(empId, deptSumId, isLock);
            return Ok(result);
        }
        //========= Private Methods =============//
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
