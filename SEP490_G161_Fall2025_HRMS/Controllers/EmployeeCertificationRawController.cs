using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;


namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeCertificationRawController : ControllerBase
    {
        private readonly IEmployeeCertificationRawRepository _repository;

        public EmployeeCertificationRawController(IEmployeeCertificationRawRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateRequest([FromForm] AddCertificationRawRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Action))
                    return BadRequest(new { message = "Action phải nhập: Create | Update | Delete." });

                var result = await _repository.CreateRequestAsync(
                    empId: request.EmpId,
                    reviewerId: request.ReviewerId,
                    file: request.File,
                    certificationName: request.CertificationName,
                    type: request.Type,
                    action: request.Action,
                    issuingOrganization: request.IssuingOrganization,
                    issueDate: request.IssueDate,
                    expirationDate: request.ExpirationDate,
                    description: request.Description,
                    targetCertificationId: request.TargetCertificationId,
                    reviewcomment: request.ReviewComment
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }




        // ============================ GET BY EMPLOYEE ===========================
        [HttpGet("employee/{empId}")]
        public async Task<IActionResult> GetByEmployee(Guid empId)
        {
            var raws = await _repository.GetByEmployeeAsync(empId);
            return Ok(raws);
        }

        // ============================ GET DETAIL ================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var raw = await _repository.GetByIdAsync(id);
            if (raw == null) return NotFound();
            return Ok(raw);
        }

        // ============================ REVIEW REQUEST ============================
        [HttpPost("review/{rawId}")]
        [Authorize(Policy = ("Per-EmployeeCertificationRaw-Review"))]
        public async Task<IActionResult> ReviewRequest(int rawId, [FromBody] ReviewRequestDto reviewDto)
        {
            if (reviewDto == null)
                return BadRequest("Dữ liệu review trống.");

            if (string.IsNullOrEmpty(reviewDto.Status))
                return BadRequest("Status bắt buộc.");

            if (reviewDto.Status == "Rejected" && string.IsNullOrWhiteSpace(reviewDto.Comment))
                return BadRequest("Comment bắt buộc khi từ chối.");

            var result = await _repository.ReviewAsync(rawId, reviewDto.Status, reviewDto.Comment, reviewDto.ReviewerId);

            if (!result) return NotFound("Yêu cầu không tồn tại.");

            return Ok(new { message = "Review completed." });
        }

    }

    

}
