using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Dtos;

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

        [HttpGet("list-department")]    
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
        [HttpGet("get-department/{id}")]
        [Authorize]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            try
            {
                var department = await _service.GetDepartmentById(id);
                return Ok(department);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("add-new-department")]
        [Authorize(Policy = ("Per-Department-Manage"))]
        public async Task<IActionResult> AddNewDepartment([FromForm] string name,[FromForm] string abbreviation, [FromForm] int? parentId)
        {

                await _service.AddNewDepartment(name,abbreviation, parentId);
                return Ok(new { message = MessageProvider.GetContent("MSG12") });

        }

        [HttpPost("add-employee-to-department")]
        [Authorize(Policy = ("Per-Department-Manage"))]
        public async Task<IActionResult> AddEmployeeToDepartment([FromForm] Guid empId, [FromForm] int deptId)
        {
            try
            {
                if (empId == Guid.Empty)
                    return BadRequest("EmpId không hợp lệ");

                await _service.AddEmployeeToDepartment(empId, deptId);
                return Ok(new { message = MessageProvider.GetContent("MSG16", empId, deptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("transfer-employee-to-department")]
        [Authorize(Policy = ("Per-Department-Manage"))]
        public async Task<IActionResult> TransferEmployeeToDepartment([FromForm] Guid empId, [FromForm] int depId)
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

        [HttpGet("list-department's-employees/{depId}")]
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
        [HttpPut("update-department/{deptId}")]
        [Authorize(Policy = ("Per-Department-Manage"))]
        public async Task<IActionResult> UpdateDepartment([FromForm] string? name, [FromForm] string? abbreviation, [FromForm] int? parentId, [FromForm] int deptId, [FromForm] Guid? headEmpId)
        {
            try
            {
                await _service.UpdateDepartment(name,abbreviation, parentId, deptId,headEmpId);
                return Ok(new { message = MessageProvider.GetContent("MSG25", deptId) });
            }
            catch (Exception ex)
            {
                return BadRequest(MessageProvider.GetContent("MSG00"));
            }
        }
        [HttpDelete("force-delete-department/{deptId}")]
        [Authorize]
        public async Task<IActionResult> ForceDeleteDepartment([FromRoute] int deptId)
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

        [HttpPut("disable-department/{deptId}")]
        [Authorize(Policy = ("Per-Department-Manage"))]
        public async Task<IActionResult> DisableDepartment(int deptId)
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
        [HttpPut("enable-department/{deptId}")]
        [Authorize(Policy = ("Per-Department-Manage"))]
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
        [HttpPost("merge")]
        [Authorize(Policy = ("Per-Department-Manage"))]
        public async Task<IActionResult> MergeDepartments([FromBody] MergeDepartmentsRequest request)
        {
            try
            {
                if (request.SourceDeptIds == null || !request.SourceDeptIds.Any())
                    return BadRequest(MessageProvider.GetContent("MSG30", "Danh sách phòng ban nguồn")); // Thông báo invalid

                if (string.IsNullOrEmpty(request.NewDeptName) || string.IsNullOrEmpty(request.NewDeptAbbreviation))
                    return BadRequest(MessageProvider.GetContent("MSG10")); // Tên phòng ban bắt buộc

                var newDept = await _service.MergeDepartmentsIntoNew(
                    request.SourceDeptIds,
                    request.NewDeptName,
                    request.NewDeptAbbreviation,
                    request.ParentDeptId
                );

                // Sử dụng MSG29: "Đã gộp phòng ban [{0}] vào phòng ban [{1}] ."
                return Ok(new
                {
                    message = MessageProvider.GetContent("MSG29", string.Join(", ", request.SourceDeptIds), newDept.DeptId),
                    newDept
                });
            }
            catch (Exception ex)
            {
                // MSG00: "Có gì đó không ổn! Hãy thử lại sau! Error {0}"
                return BadRequest(MessageProvider.GetContent("MSG00", ex.Message));
            }
        }

        [HttpPut("{id}/appoint-head")]
        public async Task<IActionResult> AppointDepartmentHead(int id, [FromBody] AppointHeadReq req)
        {
            try
            {
                await _service.AppointDepartmentHead(id, req.NewHeadId);
                return Ok(new { message = "Bổ nhiệm trưởng phòng thành công." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
