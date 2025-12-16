using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _service;
        public EmployeesController(IEmployeeRepository service)
        {
            _service = service;
        }
        [HttpGet("get-employee/{id}")]
      
        [Authorize(Policy = ("Per-Employees-View"))]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            try
            {
                // Lấy danh sách role từ claim
                var rolesClaim = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                // Hoặc nếu token lưu nhiều role trong 1 claim (dấu phẩy):
                if (rolesClaim.Count == 1 && rolesClaim[0].Contains(","))
                {
                    rolesClaim = rolesClaim[0].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                }

                // Kiểm tra Admin hoặc HR
                if (rolesClaim.Any(r => r.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                                        r.Equals("HR", StringComparison.OrdinalIgnoreCase)))
                {
                    var employee = await _service.GetEmployeeById(id);
                    return Ok(employee);
                }

                // Employee: chỉ xem hồ sơ chính mình
                var empIdClaim = User.FindFirstValue("EmpId");
                if (!Guid.TryParse(empIdClaim, out Guid empId) || empId != id)
                {
                    return StatusCode(StatusCodes.Status403Forbidden,
                                      MessageProvider.GetContent("MSG107"));
                }

                var employeeData = await _service.GetEmployeeById(id);
                return Ok(employeeData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize(Policy = ("Per-Employees-View"))]
        [HttpGet("get-employee-by-dep/{id}")]
        public async Task<IActionResult> GetEmployeesByDepId(int id)
        {
            try
            {
                var employees = await _service.GetEmployeeByDeptId(id);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("list-employee")]
        [Authorize(Policy = ("Per-Employees-View"))]

        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _service.GetAllEmployees();
            return Ok(employees);
        }


        [Authorize(Policy = ("Per-Employees-View"))]
        [HttpGet("dept-heads")]
        public async Task<IActionResult> GetAllDeptHeads()
        {
            try
            {
                var heads = await _service.GetAllDeptHeads();
                return Ok(heads);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Employees/dept-heads/{deptId}
        [Authorize(Policy = ("Per-Employees-View"))]
        [HttpGet("dept-heads/by-dept/{deptId}")]
        public async Task<IActionResult> GetDeptHeadsByDeptId(int deptId)
        {
            try
            {
                var heads = await _service.GetDeptHeadsByDeptId(deptId);
                return Ok(heads);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Policy = ("Per-Employees-View"))]
        [HttpGet("inactive-employee")]
        public async Task<IActionResult> GetInactiveEmployees()
        {
            var employees = await _service.GetInacitveEmployees();
            return Ok(employees);
        }
        [HttpPost("add-new-employee")]
        [Authorize(Policy = ("Per-Employees-Create"))]

        public async Task<IActionResult> AddNewEmployee(EmployeeCreateDto emp)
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
            try
            {
                var newEmp = new Employee
                {
                    FirstName = emp.FirstName,
                    LastName = emp.LastName,
                    CitizenIdNumber = emp.CitizenIdNumber,
                    Dob = emp.Dob,
                    Gender = emp.Gender,
                    Address = emp.Address,
                    PhoneNumber = emp.PhoneNumber,
                    HireDate = emp.HireDate,
                    NativePlace =emp.NativePlace,
                    Ethnicity= emp.Ethnicity,
                    EducationLevel= emp.EducationLevel,
                    HealthStatus= emp.HealthStatus,
                    Religion= emp.Religion,
                    Major= emp.Major,
                    TrainingType= emp.TrainingType,
                    Position = "Employee"
                };
                await _service.AddNewEmp(newEmp);
                return Ok(MessageProvider.GetContent("MSG31"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }
        [Authorize(Policy = ("Per-Employees-Update"))]
        [HttpPut("update-employee/{id}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, EmployeeUpdateDto emp)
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
            try
            {
                var updateEmp = new Employee
                {
                    FirstName = emp.FirstName,
                    LastName = emp.LastName,
                    Dob = emp.Dob,
                    PhoneNumber = emp.PhoneNumber,
                    Address = emp.Address,
                    Gender = emp.Gender,
                    HireDate = emp.HireDate,
                    NativePlace = emp.NativePlace,
                    Ethnicity = emp.Ethnicity,
                    EducationLevel = emp.EducationLevel,
                    HealthStatus = emp.HealthStatus,
                    Religion = emp.Religion,
                    Major = emp.Major,
                    TrainingType = emp.TrainingType

                };
                await _service.UpdateEmp(id, updateEmp);
                return Ok(MessageProvider.GetContent("MSG32", id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Policy = ("Per-Employees-Delete"))]
        [HttpPost("disable-employee/{id}")]
        public async Task<IActionResult> DisableEmployee(Guid id)
        {
            try
            {
                var emp = await _service.DisableEmp(id);
                return Ok(MessageProvider.GetContent("MSG33", id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Policy = ("Per-Employees-Update"))]
        [HttpPost("enable-employee/{id}")]
        public async Task<IActionResult> EnableEmployee(Guid id)
        {
            try
            {
                var emp = await _service.EnableEmp(id);
                return Ok(MessageProvider.GetContent("MSG34", id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Policy = ("Per-Employees-Delete"))]
        [HttpDelete("force-delete-employee/{id}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            try
            {
                var emp = await _service.ForceDeleteEmp(id);
                return Ok(MessageProvider.GetContent("MSG35", id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
    }
}
