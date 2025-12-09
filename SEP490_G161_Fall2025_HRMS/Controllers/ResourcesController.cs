using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceRepository _service;
        public ResourcesController(IResourceRepository service)
        {
            _service = service;
        }
        [HttpGet("Get-All-Resources")]
        [Authorize(Policy = "Per-Resources-View")]
        public async Task<IActionResult> GetAllResources()
        {
            var resources = await _service.GetAllResourcesAsync();
            return Ok(resources);
        }
        [Authorize(Policy = "Per-Resources-Create")]
        [HttpPost("Add-New-Resource")]
        public async Task<IActionResult> AddNewResource([FromForm] ResourceDto resource)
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
            try
            {
                await _service.AddNewResourceAsync(resource);
                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG57")
                }); // Thêm mới thành công
            }
            catch (Exception ex)
            {
                // Trả về lỗi 400 kèm message từ Repository (ví dụ: Path đã tồn tại)
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [Authorize(Policy = "Per-Resources-View")]
        [HttpGet("Get-Resource-By-Id/{resourceId}")]
        public async Task<IActionResult> GetResourceById([FromRoute] int resourceId)
        {
            var resource = await _service.GetResourceByIdAsync(resourceId);
            if (resource == null)
            {
                return BadRequest(MessageProvider.GetContent("MSG55",resourceId));
            }
            return Ok(resource);
        }
        [Authorize(Policy = "Per-Resources-Update")]
        [HttpPut("Update-Resource")]
        public async Task<IActionResult> UpdateResource([FromForm]ResourceUpdateDto resource)
        {
            try
            {
                var success = await _service.UpdateResourceAsync(resource);
                if (!success)
                {
                    // Trường hợp không tìm thấy ID để update
                    return BadRequest(new
                    {
                        success = false,
                        message = MessageProvider.GetContent("MSG55", resource.ResourceId)
                    });
                }
                return Ok(new
                {
                    success = true,
                    message = ""
                }); // Cập nhật thành công (dùng tạm mã MSG57 hoặc mã update tương ứng)
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [Authorize(Policy = "Per-Resources-Delete")]
        [HttpDelete("Delete-Resource/{resourceId}")]
        public async Task<IActionResult> DeleteResource([FromRoute] int resourceId)
        {
            try
            {
                var success = await _service.DeleteResourceAsync(resourceId);
                if (!success)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = MessageProvider.GetContent("MSG55", resourceId)
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG58", resourceId)
                });// Xóa thành công
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [Authorize(Policy = "Per-Resources-Delete")]
        [HttpDelete("Force-Delete-Resource/{resourceId}")]
        public async Task<IActionResult> ForceDeleteResource([FromRoute] int resourceId)
        {
            var success = await _service.ForceDeleteResourceAsync(resourceId);
            if (!success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = MessageProvider.GetContent("MSG55", resourceId)
                });
            }
            return Ok(new
                {
                    success = true,
                    message = MessageProvider.GetContent("MSG58", resourceId)
                });
        }
    }
}
