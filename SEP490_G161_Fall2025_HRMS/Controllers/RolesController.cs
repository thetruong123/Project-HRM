using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleRepository _service;
        public RolesController(IRoleRepository roleRepository)
        {
            _service = roleRepository;
        }
        [HttpGet("get-all-roles")]
        [Authorize(Policy ="Per-Roles-View")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _service.GetAllRolesAsync();
            return Ok(roles);
        }
        [Authorize(Policy = "Per-Roles-View")]
        [HttpGet("get-role-by-id/{id}")]
        public async Task<IActionResult> GetRoleById([FromRoute]int id)
        {
            var role = await _service.GetRoleByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            return Ok(role);
        }
        [Authorize(Policy = "Per-Roles-Create")]
        [HttpPost("add-role")]
        public async Task<IActionResult> AddRole([FromForm] RoleDto role)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);
                return BadRequest(new
                {
                    success = false,
                    message = MessageProvider.GetContent("MSG30", fields)
                });
            }
            var result = await _service.AddRoleAsync(role.Name,role.Description);
            if(result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG63")
                });
            }
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-Roles-Update")]
        [HttpPut("update-role")]
        public async Task<IActionResult> UpdateRole([FromForm] RoleUpdateDto role)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);
                return BadRequest(new
                {
                    success = false,
                    message = MessageProvider.GetContent("MSG30", fields)
                });
            }
            var result = await _service.UpdateRoleAsync(role);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG65", role.RoleId)
                });
            }
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-Roles-Delete")]
        [HttpDelete("delete-role/{id}")]
        public async Task<IActionResult> DeleteRole([FromRoute]int id)
        {
            var result = await _service.DeleteRoleAsync(id);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = $"Đã xóa chức vụ [{id}]"
                });
            }
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-Roles-Delete")]
        [HttpDelete("force-delete-role/{id}")]
        public async Task<IActionResult> ForceDeleteRole([FromRoute]int id)
        {
            var result = await _service.ForceDeleteRoleAsync(id);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = $"Đã xóa chức vụ [{id}]"
                });
            }
            return BadRequest(result);
        }

        [Authorize(Policy = "Per-Roles-Update")]
        [HttpPost("add-role-to-group")]
        public async Task<IActionResult> AddRoleToGroupAsync(int roleId, int groupId)
        {
            var result = await _service.AddRoleToGroupAsync(roleId, groupId);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG68", roleId, groupId)
                });
            }
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-Roles-Delete")]
        [HttpDelete("remove-role-from-group")]
        public async Task<IActionResult> RemoveRoleFromGroupAsync(int roleId, int groupId)
        {
            var result = await _service.RemoveRoleFromGroupAsync(roleId, groupId);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG70", roleId, groupId)
                });
            }
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-Roles-Update")]
        [HttpPost("add-role-to-user")]
        public async Task<IActionResult> AddRoleToUserAsync(int roleId, int userId)
        {
            var result = await _service.AddRoleToUserAsync(roleId, userId);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG72", roleId, userId)
                });
            }
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-Roles-Delete")]
        [HttpDelete("remove-role-from-user")]
        public async Task<IActionResult> RemoveRoleFromUserAsync(int roleId, int userId)
        {
            var result = await _service.RemoveRoleFromUserAsync(roleId, userId);
            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG74", roleId, userId)
                });
            }
            return BadRequest(result);
        }
        //API : Thêm Role cho nheièu User cùng lúc
        // Client gửi JSON: { "roleId": 1, "userIds": [10, 15, 20] }
        [Authorize(Policy = "Per-Roles-Update")]
        [HttpPost("add-role-to-users-bulk")]
        public async Task<IActionResult> AddRoleToUsersBulk([FromBody] BulkRoleAssignmentDto dto)
        {
            if (dto.UserIds == null || !dto.UserIds.Any())
            {
                return BadRequest(MessageProvider.GetContent("MSG30", "UserIds list is empty"));
            }

            var result = await _service.AddRoleToUsersAsync(dto.RoleId, dto.UserIds);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        // API: Xóa Role khỏi nhiều User cùng lúc
        // Dùng HttpPost thay vì HttpDelete để gửi Body an toàn hơn trên một số server
        [Authorize(Policy = "Per-Roles-Delete")]
        [HttpPost("remove-role-from-users-bulk")]
        public async Task<IActionResult> RemoveRoleFromUsersBulk([FromBody] BulkRoleAssignmentDto dto)
        {
            if (dto.UserIds == null || !dto.UserIds.Any())
            {
                return BadRequest(MessageProvider.GetContent("MSG30", "UserIds list is empty"));
            }

            var result = await _service.RemoveRoleFromUsersAsync(dto.RoleId, dto.UserIds);

            return result.Success ? Ok(result) : BadRequest(result);
        }

    }
}
