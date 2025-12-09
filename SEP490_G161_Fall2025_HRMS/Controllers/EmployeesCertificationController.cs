using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesCertificationController : ControllerBase
    {
        private readonly IEmployeeCertificationRepository _certRepo;

        public EmployeesCertificationController(IEmployeeCertificationRepository certRepo)
        {
            _certRepo = certRepo;
        }

        // ------------------- Lấy danh sách chứng chỉ của nhân viên -------------------
        [HttpGet("list")]
        public async Task<IActionResult> GetByEmployeeId(Guid empId)
        {
            var certs = await _certRepo.GetByEmployeeIdAsync(empId);
            return Ok(certs);
        }

        // ------------------- Lấy chứng chỉ theo Id -------------------
        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cert = await _certRepo.GetByIdAsync(id);
            if (cert == null) return NotFound(MessageProvider.GetContent("MSG119"));
            return Ok(cert);
        }

        // ------------------- Thêm chứng chỉ -------------------
        [HttpPost("add")]
        [Consumes("multipart/form-data")]
        [Authorize(Policy = ("Per-EmployeesCertification-Manage"))]
        public async Task<IActionResult> AddCertification([FromForm] AddCertificationRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest(MessageProvider.GetContent("MSG130"));

            var result = await _certRepo.AddCertificationAsync(
                request.EmpId,
                request.File,
                request.CertificationName,
                request.Type,
                request.IssuingOrganization,
                request.IssueDate,
                request.ExpirationDate,
                request.Description
            );

            if (!result.Success) return BadRequest(result.Message);
            return Ok(result.Message);
        }

        [HttpPut("update/{id:int}")]
        [Consumes("multipart/form-data")]
        [Authorize(Policy = ("Per-EmployeesCertification-Manage"))]
        public async Task<IActionResult> UpdateCertification(int id, [FromForm] UpdateCertificationRequest request)
        {
            var cert = new EmployeeCertification
            {
                CertificationName = request.CertificationName,
                Type = request.Type,
                IssuingOrganization = request.IssuingOrganization,
                IssueDate = request.IssueDate,
                ExpirationDate = request.ExpirationDate,
                Description = request.Description
            };

            var result = await _certRepo.UpdateCertificationAsync(id, cert, request.File);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result.Message);
        }


        // ------------------- Xoá chứng chỉ -------------------
        [HttpDelete("delete/{id:int}")]
        [Authorize(Policy = ("Per-EmployeesCertification-Manage"))]
        public async Task<IActionResult> DeleteCertification(int id)
        {
            var result = await _certRepo.DeleteAsync(id);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result.Message);
        }
    }
}
