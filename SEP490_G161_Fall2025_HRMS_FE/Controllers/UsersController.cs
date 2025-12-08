using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http.Headers;
using System.Security.Claims;
namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class UsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Hàm tạo HttpClient với JWT token
        // Tạo HttpClient với JWT token từ session
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

            var token = HttpContext.Session.GetString("JwtToken"); // Phải trùng với AuthController
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            // gọi API backend
            var response = await client.GetAsync("api/Users/users?status=Active");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Không thể tải danh sách user.";
                return View(null);
            }

            var json = await response.Content.ReadAsStringAsync();

            // deserialize về model User
            var users = System.Text.Json.JsonSerializer.Deserialize<List<User>>(json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(users);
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
