using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionRepsitory _service;
        public PermissionsController(IPermissionRepsitory permissionRepository)
        {
            _service = permissionRepository;
        }
        [HttpGet("get-all-permissions")]    
        public async Task<IActionResult> GetAllPermissions()
        {
            var permissions = await _service.GetAllPermissionsAsync();
            return Ok(permissions);
        }
        [HttpGet("get-permission-by-id/{id}")]
        public async Task<IActionResult> GetPermissionById([FromRoute]int id)
        {
            var permission = await _service.GetPermissionByIdAsync(id);
            if (permission == null)
            {
                return NotFound();
            }
            return Ok(permission);
        }
        [HttpPost("add-permission")]
        public async Task<IActionResult> AddPermission([FromForm] PermissionDto per)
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
            var result = await _service.AddPermissionAsync(per.ResourceId, per.Action);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPut("update-permission")]
        public async Task<IActionResult> UpdatePermission([FromForm] PermissionUpdateDto per)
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
            var result = await _service.UpdatePermissionAsync(per);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpDelete("delete-permission/{id}")]
        public async Task<IActionResult> DeletePermission([FromRoute] int id)
        {
            var result = await _service.DeletePermissionAsync(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("add-role-to-permission")]
        public async Task<IActionResult> AddRoleToPermission([FromForm] int permissionId, [FromForm] int roleId)
        {
            var result = await _service.AddRoleToPermissionAsync(permissionId, roleId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("remove-role-from-permission")]
        public async Task<IActionResult> RemoveRoleFromPermission([FromForm] int permissionId, [FromForm] int roleId)
        {
            var result = await _service.RemoveRoleFromPermissionAsync(permissionId, roleId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
