using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Authorization;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupRepository _service;
        public GroupsController(IGroupRepository service)
        {
            _service = service;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddGroup([FromForm]GroupDto gr)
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

            return Ok(new { message = "Not available now!" });
        }
        [HttpGet]
        public async Task<List<Group>> GetAllGroup()
        {
            return  await _service.GetAllGroupsAsync();            
        }

    }
}
