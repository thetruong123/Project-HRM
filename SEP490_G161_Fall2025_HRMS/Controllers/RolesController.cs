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
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _service.GetAllRolesAsync();
            return Ok(roles);
        }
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

                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            var result = await _service.AddRoleAsync(role.Name,role.Description);
            if(result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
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
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }
            var result = await _service.UpdateRoleAsync(role);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpDelete("delete-role/{id}")]
        public async Task<IActionResult> DeleteRole([FromRoute]int id)
        {
            var result = await _service.DeleteRoleAsync(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpDelete("force-delete-role/{id}")]
        public async Task<IActionResult> ForceDeleteRole([FromRoute]int id)
        {
            var result = await _service.ForceDeleteRoleAsync(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("add-role-to-group")]
        public async Task<IActionResult> AddRoleToGroupAsync(int roleId, int groupId)
        {
            var result = await _service.AddRoleToGroupAsync(roleId, groupId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpDelete("remove-role-from-group")]
        public async Task<IActionResult> RemoveRoleFromGroupAsync(int roleId, int groupId)
        {
            var result = await _service.RemoveRoleFromGroupAsync(roleId, groupId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("add-role-to-user")]
        public async Task<IActionResult> AddRoleToUserAsync(int roleId, int userId)
        {
            var result = await _service.AddRoleToUserAsync(roleId, userId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpDelete("remove-role-from-user")]
        public async Task<IActionResult> RemoveRoleFromUserAsync(int roleId, int userId)
        {
            var result = await _service.RemoveRoleFromUserAsync(roleId, userId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

    }
}
