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
        public async Task<IActionResult> GetAllOvertimeRequests()
        {
            var requests = await _repository.GetAllAsync();
            return Ok(requests);
        }

        /// <summary>
        /// Gửi yêu cầu tăng ca
        /// </summary>
        [HttpPost("add-overtime-request")]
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
    }
}
