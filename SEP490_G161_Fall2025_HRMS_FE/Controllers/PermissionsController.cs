using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class PermissionsController : BaseController
    {
        public PermissionsController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
            : base(httpClientFactory, configuration)
        {
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách Permissions để hiển thị bảng
            var permissions = await GetApiDataAsync<List<PermissionViewModel>>("api/Permissions/get-all-permissions");

            // QUAN TRỌNG: Lấy danh sách Resources để hiển thị Dropdown chọn Resource trong Modal
            var resources = await GetApiDataAsync<List<ResourceViewModel>>("api/Resources/Get-All-Resources");
            ViewBag.Resources = resources ?? new List<ResourceViewModel>();

            return View(permissions ?? new List<PermissionViewModel>());
        }

        // 2. Thêm mới (POST JSON)
        [HttpPost]
        public async Task<IActionResult> Create(PermissionDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("\n", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { success = false, message = errors });
            }

            var formData = ToMultipartFormData(dto);
            // Gọi API
            var result = await PostApiDataAsync<object>("api/Permissions/add-permission", formData);

            if (result != null && IsSuccess(result))
            {
                return Ok(result);
            }

            return BadRequest(result ?? new { success = false, message = "Lỗi khi thêm quyền." });
        }

        // 3. Cập nhật (POST JSON)
        [HttpPost]
        public async Task<IActionResult> Update(PermissionUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("\n", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { success = false, message = errors });
            }

            var formData = ToMultipartFormData(dto);
            // Gọi API Update (PUT)
            var result = await PutApiDataWithFormAsync<object>("api/Permissions/update-permission", formData);

            if (result != null && IsSuccess(result))
            {
                return Ok(result);
            }

            return BadRequest(result ?? new { success = false, message = "Lỗi khi cập nhật quyền." });
        }

        // 4. Xóa (POST JSON)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            // API Delete
            var result = await DeleteApiDataAsync<object>($"api/Permissions/delete-permission/{id}");

            if (result != null && IsSuccess(result))
            {
                return Ok(result);
            }

            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa quyền." });
        }

        // Helper check kết quả trả về từ API (dynamic)
        private bool IsSuccess(dynamic result)
        {
            try
            {
                if (result is System.Text.Json.JsonElement element)
                {
                    if (element.TryGetProperty("success", out var prop))
                        return prop.GetBoolean();
                }
                return (bool)result.success;
            }
            catch
            {
                return false;
            }
        }
    }
}
