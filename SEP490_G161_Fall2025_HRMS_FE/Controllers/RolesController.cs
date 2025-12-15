using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class RolesController : BaseController
    {
        public RolesController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
            : base(httpClientFactory, configuration)
        {
        }
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK, không lỗi
        }

        // --- PHẦN 1: CRUD ROLE ---

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roles = await GetApiDataAsync<List<RoleViewModel>>("api/Roles/get-all-roles");
            return View(roles ?? new List<RoleViewModel>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("\n", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { success = false, message = errors });
            }

            var formData = ToMultipartFormData(dto);
            var result = await PostApiDataAsync<object>("api/Roles/add-role", formData);

           

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi thêm Role." });
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoleUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("\n", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { success = false, message = errors });
            }

            var formData = ToMultipartFormData(dto);
            var result = await PutApiDataWithFormAsync<object>("api/Roles/update-role", formData);

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi cập nhật Role." });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await DeleteApiDataAsync<object>($"api/Roles/delete-role/{id}");

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa Role." });
        }

        [HttpPost]
        public async Task<IActionResult> ForceDelete(int id)
        {
            var result = await DeleteApiDataAsync<object>($"api/Roles/force-delete-role/{id}");

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa vĩnh viễn Role." });
        }


        // --- PHẦN 2: CONFIG PERMISSIONS (PHÂN QUYỀN) ---

        [HttpGet]
        public async Task<IActionResult> Config(int id)
        {
            // 1. Lấy thông tin Role (để biết tên và các quyền đang có)
            var role = await GetApiDataAsync<RoleViewModel>($"api/Roles/get-role-by-id/{id}");
            if (role == null) return NotFound("Không tìm thấy Role");

            // 2. Lấy danh sách tất cả Permissions (để vẽ checkbox)
            var allPermissions = await GetApiDataAsync<List<PermissionViewModel>>("api/Permissions/get-all-permissions");

            // 3. Lấy danh sách Resources (để Group permissions theo Resource cho dễ nhìn)
            var resources = await GetApiDataAsync<List<ResourceViewModel>>("api/Resources/Get-All-Resources");

            // Đóng gói gửi sang View
            ViewBag.AllPermissions = allPermissions ?? new List<PermissionViewModel>();
            ViewBag.Resources = resources ?? new List<ResourceViewModel>();

            return View(role);
        }

        // Action này được gọi khi user check/uncheck vào ô checkbox trên ma trận
        [HttpPost]
        public async Task<IActionResult> TogglePermission(int roleId, int permissionId, bool enable)
        {
            // Chuẩn bị form data
            var formData = new MultipartFormDataContent();
            formData.Add(new StringContent(roleId.ToString()), "roleId");
            formData.Add(new StringContent(permissionId.ToString()), "permissionId");

            object result;
            if (enable)
            {
                // Gọi API Add
                result = await PostApiDataAsync<object>("api/Permissions/add-role-to-permission", formData);
            }
            else
            {
                // Gọi API Remove (Api của bạn là RemoveRoleFromPermission)
                result = await PostApiDataAsync<object>("api/Permissions/remove-role-from-permission", formData);
            }

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Cập nhật quyền thất bại" });
        }

        private bool IsSuccess(dynamic result)
        {
            try
            {
                if (result is System.Text.Json.JsonElement element)
                {
                    if (element.TryGetProperty("success", out var prop)) return prop.GetBoolean();
                }
                return (bool)result.success;
            }
            catch { return false; }
        }
    }
}
