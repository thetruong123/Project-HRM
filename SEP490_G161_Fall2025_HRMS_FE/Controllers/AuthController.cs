using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IHttpClientFactory httpClientFactory, ILogger<AuthController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/"); // Địa chỉ BE

                // 🔹 Sử dụng FormUrlEncodedContent đúng chuẩn cho POST login
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("email", model.Email),
                    new KeyValuePair<string, string>("password", model.Password)
                });

                var response = await client.PostAsync("api/Users/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var user = JsonSerializer.Deserialize<UserResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (user == null)
                    {
                        ViewBag.Error = "Không nhận được dữ liệu người dùng từ server.";
                        return View(model);
                    }

                    // 🔹 Lưu thông tin người dùng vào Session
                    HttpContext.Session.SetString("UserEmail", user.Email ?? "");
                    HttpContext.Session.SetString("UserRole", user.RoleName ?? "");
                    HttpContext.Session.SetString("UserName", user.Username ?? "");

                    // (Tùy chọn) Lưu cookie login name
                    Response.Cookies.Append("UserEmail", user.Email ?? "", new CookieOptions
                    {
                        HttpOnly = true,
                        Expires = DateTimeOffset.Now.AddHours(2)
                    });
                    if(user.RoleName == "Admin")
                        return RedirectToAction("Index", "AdminDashboard");
                    else if(user.RoleName == "Employees")
                        return RedirectToAction("Index", "EmployeeDashboard");
                    else

                        return RedirectToAction("Login", "Auth");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                    return View(model);
                }
                else
                {
                    ViewBag.Error = $"Lỗi server: {response.StatusCode}";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi kết nối tới máy chủ API.");
                ViewBag.Error = "Không thể kết nối tới máy chủ.";
                return View(model);
            }
        }

        public async Task<IActionResult> Logout()
        {
            try
            {
                // Gọi API logout backend (nếu có)
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");
                await client.PostAsync("api/Users/logout", null);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể gọi API logout backend.");
            }

            // Xóa cookie authentication của ASP.NET Core
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Xóa session & các cookie phụ khác
            HttpContext.Session.Clear();
            Response.Cookies.Delete("UserEmail");

            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccessDenied() => View();
    }

    // ==============================
    // DTO để nhận phản hồi từ backend
    // ==============================
    public class UserResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string RoleName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "";
    }
}
