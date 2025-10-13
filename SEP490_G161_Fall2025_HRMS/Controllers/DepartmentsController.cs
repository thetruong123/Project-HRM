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

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetDepartmentList()
        {
            try
            {
                var result = await _service.ViewListDepartment();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNewDepartment([FromForm] string name, [FromForm] int? parentId)
        {
            try
            {
                await _service.AddNewDepartment(name, parentId);
                return Ok(new { message = MessageProvider.GetContent("MSG12") });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("add-employee")]
        [Authorize(Roles = "Admin")]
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

        [HttpPost("transfer-employee")]
        [Authorize(Roles = "Admin")]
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
    }
}
