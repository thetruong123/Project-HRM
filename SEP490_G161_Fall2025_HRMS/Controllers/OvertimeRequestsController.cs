using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OvertimeRequestsController : ControllerBase
    {
        private readonly IOvertimeRequestRepository _repository;

        public OvertimeRequestsController(IOvertimeRequestRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Lấy danh sách tất cả yêu cầu tăng ca
        /// </summary>
        [HttpGet("list-overtime-requests")]
        [Authorize]
        public async Task<IActionResult> GetAllOvertimeRequests()
        {
            var requests = await _repository.GetAllAsync();
            return Ok(requests);
        }

        /// <summary>
        /// Gửi yêu cầu tăng ca
        /// </summary>
        [HttpPost("add-overtime-request")]
        [Authorize]
        public async Task<IActionResult> AddOvertimeRequest([FromBody] OvertimeRequestCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _repository.AddAsync(dto);

            return Ok(new
            {
                message = MessageProvider.GetContent("MSG47"),
            });
        }

        /// Duyệt yêu cầu tăng ca
        [HttpPost("approve-overtime-request")]
        [Authorize]
        public async Task<IActionResult> ApproveOvertime([FromBody] OvertimeRequestApproveDto dto)
        {
            await _repository.ApproveAsync(dto);
            return Ok(new { message = MessageProvider.GetContent("MSG53") });
        }

        /// Từ chối yêu cầu tăng ca
        [HttpPost("reject-overtime-request")]
        [Authorize]
        public async Task<IActionResult> RejectOvertime([FromBody] OvertimeRequestRejectDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RejectReason))
                return BadRequest(new { message = MessageProvider.GetContent("MSG54") });

            await _repository.RejectAsync(dto);
            return Ok(new { message = MessageProvider.GetContent("MSG52") });
        }
    }
}
