using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Services.AI;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIChatController : ControllerBase
    {
        private readonly AiAgentService _aiAgentService;

        public AIChatController(AiAgentService aiAgentService)
        {
            _aiAgentService = aiAgentService;
        }
        [HttpGet("chat")]
        public async Task<IActionResult> Chat([FromQuery] string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return BadRequest("Tin nhắn không được để trống.");
            }

            var response = await _aiAgentService.ProcessUserRequest(message);
            return Ok(new { response });
        }

    }
}
