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
        public async Task<IActionResult> GetGroupById([FromRoute] int id)
        {
            var group = await _service.GetGroupByIdAsync(id);
            return group == null
                ? NotFound(MessageProvider.GetContent("MSG78", id))
                : Ok(group);
        }
        [Authorize(Policy = "Per-Groups-Create")]
        [HttpPost("add-group")]
        public async Task<IActionResult> AddGroup([FromForm] GroupDto dto)
        {
            if (!ModelState.IsValid)
            {
                var fields = string.Join(", ", ModelState.Where(x => x.Value?.Errors.Count > 0).Select(x => x.Key));
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            // Sửa tên hàm: AddGroup -> AddGroupAsync
            var result = await _service.AddGroupAsync(dto.Name, dto.Description ?? "");
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [Authorize(Policy = "Per-Groups-Update")]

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

        // 1. Delete thường (An toàn)
        [Authorize(Policy = "Per-Groups-Delete")]
        [HttpDelete("delete-group/{groupId}")]
        public async Task<IActionResult> DeleteGroup([FromRoute] int groupId)
        {
            // Sửa tên hàm: DeleteGroup -> DeleteGroupAsync
            var result = await _service.DeleteGroupAsync(groupId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // 2. Force Delete (Mới thêm)
        [Authorize(Policy = "Per-Groups-Delete")]
        [HttpDelete("force-delete-group/{groupId}")]
        public async Task<IActionResult> ForceDeleteGroup([FromRoute] int groupId)
        {
            var result = await _service.ForceDeleteGroupAsync(groupId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // 3. Single User Action (Sửa tên hàm cho khớp Repo)
        [Authorize(Policy = "Per-Groups-Update")]
        [HttpPost("{groupId}/add-user/{userId}")]
        public async Task<IActionResult> AddUserToGroup([FromRoute] int groupId, [FromRoute] int userId)
        {
            var result = await _service.AddUserToGroupAsync(groupId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Policy = "Per-Groups-Update")]
        [HttpDelete("{groupId}/remove-user/{userId}")]
        public async Task<IActionResult> RemoveUserFromGroup([FromRoute] int groupId, [FromRoute] int userId)
        {
            var result = await _service.RemoveUserFromGroupAsync(groupId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // 4. Move Users (Chuyển người từ nhóm này sang nhóm kia)
        [Authorize(Policy = "Per-Groups-Update")]
        [HttpPost("move-users")]
        public async Task<IActionResult> MoveUsers([FromQuery] int sourceGroupId, [FromQuery] int targetGroupId)
        {
            var result = await _service.MoveUsersFromGroupToGroupAsync(sourceGroupId, targetGroupId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ==========================================
        // PHẦN BỔ SUNG: BULK ACTIONS (THAO TÁC HÀNG LOẠT)
        // ==========================================

        // Thêm Group cho nhiều User cùng lúc (UI chọn nhiều dòng user -> add vào group)
        [Authorize(Policy = "Per-Groups-Update")]
        [HttpPost("add-group-to-users-bulk")]
        public async Task<IActionResult> AddGroupToUsersBulk([FromBody] BulkGroupAssignmentDto dto)
        {
            if (dto.UserIds == null || !dto.UserIds.Any())
            {
                return BadRequest(MessageProvider.GetContent("MSG30", "UserIds list is empty"));
            }

            var result = await _service.AddGroupToUsersAsync(dto.GroupId, dto.UserIds);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // Xóa Group khỏi nhiều User cùng lúc
        [Authorize(Policy = "Per-Groups-Delete")]
        [HttpPost("remove-group-from-users-bulk")]
        public async Task<IActionResult> RemoveGroupFromUsersBulk([FromBody] BulkGroupAssignmentDto dto)
        {
            if (dto.UserIds == null || !dto.UserIds.Any())
            {
                return BadRequest(MessageProvider.GetContent("MSG30", "UserIds list is empty"));
            }

            var result = await _service.RemoveGroupFromUsersAsync(dto.GroupId, dto.UserIds);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

}
