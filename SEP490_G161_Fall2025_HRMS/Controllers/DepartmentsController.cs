using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository _service;
        public DepartmentsController(IDepartmentRepository service)
        {
            _service = service;
        }

        [HttpGet("list")]
        [Authorize]
        public async Task<IActionResult> GetDepartmentList(int choice)
        {
            try
            {
                var result = await _service.ViewListDepartment(choice);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddNewDepartment([FromForm] string name, [FromForm] int? parentId)
        {

                await _service.AddNewDepartment(name, parentId);
                return Ok(new { message = MessageProvider.GetContent("MSG12") });

        }

        [HttpPost("add-employee")]
        [Authorize]
        public async Task<IActionResult> AddEmployeeToDepartment([FromForm] int empId, [FromForm] int depId)
        {
            try
            {
                await _service.AddEmployeeToDepartment(empId, depId);
                return Ok(new { message = MessageProvider.GetContent("MSG16", empId, depId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("transfer-employee")]
        [Authorize]
        public async Task<IActionResult> TransferEmployeeToDepartment([FromForm] int empId, [FromForm] int depId)
        {
            try
            {
                await _service.TransferEmployeeToDepartment(empId, depId);
                return Ok(new { message = MessageProvider.GetContent("MSG17", empId, depId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{depId}/employees")]
        [Authorize]
        public async Task<IActionResult> GetEmployeesByDepartmentId(int depId)
        {
            try
            {
                var employees = await _service.GetEmployeesByDepartmentId(depId);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return BadRequest(MessageProvider.GetContent("MSG13"));
            }
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> UpdateDepartment([FromForm] string? name, [FromForm] int? parentId, [FromForm] int deptId)
        {
            try
            {
                await _service.UpdateDepartment(name, parentId, deptId);
                return Ok(new { message = MessageProvider.GetContent("MSG25", deptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(MessageProvider.GetContent("MSG00"));
            }
        }
        [HttpDelete("force-delete")]
        [Authorize]
        public async Task<IActionResult> ForceDeleteDepartment([FromForm] int deptId)
        {
            try
            {
                await _service.ForceDeleteDepartment(deptId);
                return Ok(new { message = MessageProvider.GetContent("MSG26", deptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("disable")]
        [Authorize]
        public async Task<IActionResult> DisableDepartment([FromForm] int deptId)
        {
            try
            {
                await _service.DisableDepartment(deptId);
                return Ok(new { message = MessageProvider.GetContent("MSG27", deptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("enable")]
        [Authorize]
        public async Task<IActionResult> EnableDepartment([FromForm] int deptId)
        {
            try
            {
                await _service.EnableDepartment(deptId);
                return Ok(new { message = MessageProvider.GetContent("MSG28", deptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("merge")]
        [Authorize]
        public async Task<IActionResult> MergeDepartments([FromForm] int sourceDeptId, [FromForm] int targetDeptId)
        {
            try
            {
                await _service.Mergedepartments(sourceDeptId, targetDeptId);
                return Ok(new { message = MessageProvider.GetContent("MSG29", sourceDeptId, targetDeptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
