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
            await _service.AddGroup(gr.Name, gr.Description);
            DynamicAuthorizationPolicyProvider.AddPolicy(gr.Name);
            return Ok(new { message = "Group added successfully" });
        }
        [HttpGet]
        public async Task<List<Group>> GetAllGroup()
        {
            return  await _service.GetAllGroupsAsync();            
        }
        [HttpGet("test")]
        [Authorize(Policy = "Group-IT")]
        public IActionResult Test()
        {
            return Ok(new { message = "Accept" });
        }
        [HttpGet("policies")]
        public IActionResult GetAllPolicies()
        {
            var policies = DynamicAuthorizationPolicyProvider.Policies.Keys.ToList();
            if (!policies.Any())
                return Ok(new { message = "⚠️ No policies currently loaded." });

            return Ok(new { count = policies.Count, policies });
        }
    }
}
