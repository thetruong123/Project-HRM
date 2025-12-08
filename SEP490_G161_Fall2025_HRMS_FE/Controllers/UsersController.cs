using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http.Headers;
using System.Security.Claims;
namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class UsersController : BaseController
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UsersController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
            : base(httpClientFactory, configuration)
        {
        }
        [HttpGet]
        public async Task<IActionResult> Index(string? keyword, int? deptId, int pageIndex = 1)
        {
            int pageSize = 10; // Mặc định 10 dòng/trang

            // a. Gọi API lấy danh sách User (Kèm query string)
            // Xây dựng URL query
            var queryUrl = $"api/Users/users?pageIndex={pageIndex}&pageSize={pageSize}";
            if (!string.IsNullOrEmpty(keyword)) queryUrl += $"&keyword={Uri.EscapeDataString(keyword)}";
            if (deptId.HasValue) queryUrl += $"&deptId={deptId}";

            var pagedResult = await GetApiDataAsync<PagedResult<UserViewDto>>(queryUrl);

            // b. Gọi API lấy dữ liệu bổ trợ (Roles, Groups, Departments)
            // Để hiển thị trong Modal Bulk Action và Dropdown lọc
            var roles = await GetApiDataAsync<List<RoleViewModel>>("api/Roles/get-all-roles");
            var groups = await GetApiDataAsync<List<GroupViewModel>>("api/Groups/get-all-groups");
            var departments = await GetApiDataAsync<List<DepartmentVM>>("api/Departments/list-department?choice=0");

            // c. Đẩy dữ liệu sang View
            ViewBag.AllRoles = roles ?? new List<RoleViewModel>();
            ViewBag.AllGroups = groups ?? new List<GroupViewModel>();
            ViewBag.AllDepartments = departments ?? new List<DepartmentVM>();

            // d. Lưu trạng thái lọc để hiển thị lại trên UI (giữ giá trị trong ô input/select)
            ViewBag.CurrentKeyword = keyword;
            ViewBag.CurrentDeptId = deptId;
            ViewBag.CurrentPage = pagedResult?.PageIndex ?? 1;
            ViewBag.TotalPages = pagedResult?.TotalPages ?? 0;
            ViewBag.TotalCount = pagedResult?.TotalCount ?? 0;

            // Trả về danh sách Items (UserViewDto)
            return View(pagedResult?.Items ?? new List<UserViewDto>());
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(int userId)
        {
            // Gọi API: POST api/Users/reset-password/{userId}
            // Không cần body, chỉ cần route param
            var result = await PostEmptyApiDataAsync<object>($"api/Users/reset-password/{userId}");

            if (result != null && IsSuccess(result))
            {
                return Ok(result);
            }

            return BadRequest(result ?? new { success = false, message = "Lỗi khi reset mật khẩu." });
        }
        [HttpPost]
        public async Task<IActionResult> DisableUser(int userId)
        {
            // Gọi API: POST api/Users/disable-user/{userId}
            var result = await PostEmptyApiDataAsync<object>($"api/Users/disable-user/{userId}");

            if (result != null && IsSuccess(result))
            {
                return Ok(result);
            }

            return BadRequest(result ?? new { success = false, message = "Lỗi khi vô hiệu hóa tài khoản." });
        }
        [HttpPost]
        public async Task<IActionResult> ActiveUser(int userId)
        {
            // Gọi API: POST api/Users/active-user/{userId}
            var result = await PostEmptyApiDataAsync<object>($"api/Users/active-user/{userId}");

            if (result != null && IsSuccess(result))
            {
                return Ok(result);
            }

            return BadRequest(result ?? new { success = false, message = "Lỗi khi kích hoạt tài khoản." });
        }
        // ==========================================
        // BULK ACTIONS (ROLE)
        // ==========================================

        [HttpPost]
        public async Task<IActionResult> BulkAddRole([FromBody] BulkRoleAssignmentDto data)
        {
            // Gọi API: POST api/Roles/add-role-to-users-bulk
            var result = await PostJsonApiDataAsync<object>("api/Roles/add-role-to-users-bulk", data);

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi thêm Role hàng loạt" });
        }

        [HttpPost]
        public async Task<IActionResult> BulkRemoveRole([FromBody] BulkRoleAssignmentDto data)
        {
            // Gọi API: POST api/Roles/remove-role-from-users-bulk
            var result = await PostJsonApiDataAsync<object>("api/Roles/remove-role-from-users-bulk", data);

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa Role hàng loạt" });
        }

        // ==========================================
        // BULK ACTIONS (GROUP)
        // ==========================================

        [HttpPost]
        public async Task<IActionResult> BulkAddGroup([FromBody] BulkGroupAssignmentDto data)
        {
            // Gọi API: POST api/Groups/add-group-to-users-bulk
            var result = await PostJsonApiDataAsync<object>("api/Groups/add-group-to-users-bulk", data);

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi thêm Group hàng loạt" });
        }

        [HttpPost]
        public async Task<IActionResult> BulkRemoveGroup([FromBody] BulkGroupAssignmentDto data)
        {
            // Gọi API: POST api/Groups/remove-group-from-users-bulk
            var result = await PostJsonApiDataAsync<object>("api/Groups/remove-group-from-users-bulk", data);

            if (result != null && IsSuccess(result)) return Ok(result);
            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa Group hàng loạt" });
        }

        // Helper check success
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
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

            // Lấy JWT từ session
            

            // Lấy UserId từ Claims
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Json(new { success = false, message = "Không tìm thấy UserId trong token." });

            if (!int.TryParse(userIdStr, out int userId))
                return Json(new { success = false, message = "UserId không hợp lệ." });

            try
            {
                // Sử dụng HttpClientFactory
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");
                

                // Form content gửi lên API
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["userId"] = userId.ToString(),
                    ["currentPassword"] = model.CurrentPassword,
                    ["newPassword"] = model.NewPassword
                });

                var response = await client.PutAsync("api/Users/ChangePassword", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Giả sử API trả JSON { message: "..." }
                    var result = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody,
                        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return Json(new { success = true, message = result?["message"] ?? "Đổi mật khẩu thành công." });
                }

                // Trường hợp lỗi từ backend
                var errorResult = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return Json(new { success = false, message = errorResult?["message"] ?? "Đổi mật khẩu thất bại." });
            }
            catch (Exception ex)
            {
                // Ghi log nếu cần
                return Json(new { success = false, message = $"Lỗi khi gọi API: {ex.Message}" });
            }
        }


    }
}
