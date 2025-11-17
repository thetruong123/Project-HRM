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

        [HttpGet("get-all-groups")]
        public async Task<IActionResult> GetAllGroups()
            => Ok(await _service.GetAllGroupsAsync());

        [HttpGet("get-group-by-id/{id}")]
        public async Task<IActionResult> GetGroupById([FromRoute]int id)
        {
            var group = await _service.GetGroupByIdAsync(id);
            return group == null
                ? NotFound(MessageProvider.GetContent("MSG78", id))
                : Ok(group);
        }

        [HttpPost("add-group")]
        public async Task<IActionResult> AddGroup([FromForm] GroupDto dto)
        {
            if (!ModelState.IsValid)
            {
                var fields = string.Join(", ", ModelState.Where(x => x.Value?.Errors.Count > 0).Select(x => x.Key));
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            var result = await _service.AddGroup(dto.Name, dto.Description ?? "");
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("update-group")]
        public async Task<IActionResult> UpdateGroup([FromForm] GroupUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var fields = string.Join(", ", ModelState.Where(x => x.Value?.Errors.Count > 0).Select(x => x.Key));
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            var result = await _service.UpdateGroupAsync(dto.GroupId, dto.Name, dto.Description ?? "");
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete-group/{groupId}")]
        public async Task<IActionResult> DeleteGroup([FromRoute]int groupId)
        {
            var result = await _service.DeleteGroup(groupId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{groupId}/add-user/{userId}")]
        public async Task<IActionResult> AddUserToGroup([FromRoute] int groupId, [FromRoute]int userId)
        {
            var result = await _service.AddEmployeeToGroup(groupId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{groupId}/remove-user/{userId}")]
        public async Task<IActionResult> RemoveUserFromGroup([FromRoute] int groupId, [FromRoute] int userId)
        {
            var result = await _service.RemoveEmployeeFromGroup(groupId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("move-users")]
        public async Task<IActionResult> MoveUsers([FromQuery] int sourceGroupId, [FromQuery] int targetGroupId)
        {
            var result = await _service.MoveUsersFromGroupToGroupAsync(sourceGroupId, targetGroupId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

}
