using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http;
using System.Security.Claims;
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
                client.BaseAddress = new Uri("https://localhost:7193/"); // Backend API

                var content = new FormUrlEncodedContent(new[]
                {
            new KeyValuePair<string, string>("email", model.Email),
            new KeyValuePair<string, string>("password", model.Password)
        });

                var response = await client.PostAsync("api/Users/login", content);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        var errorObj = JsonSerializer.Deserialize<ErrorResponse>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        ViewBag.Error = errorObj?.Message ?? $"Lỗi server: {response.StatusCode}";
                    }
                    catch
                    {
                        ViewBag.Error = $"Lỗi server: {response.StatusCode}";
                    }
                    return View(model);
                }

                // Deserialize token + user info
                var userResp = JsonSerializer.Deserialize<UserTokenResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (userResp == null || string.IsNullOrEmpty(userResp.Token))
                {
                    ViewBag.Error = "Không nhận được token từ server.";
                    return View(model);
                }

                // ================================
                // 🔹 Tạo claims cho cookie
                // ================================
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userResp.User.UserId.ToString()),
            new Claim(ClaimTypes.Name, userResp.User.Username ?? ""),
            new Claim(ClaimTypes.Email, userResp.User.Email ?? "")
        };

                if (userResp.User.EmpId != Guid.Empty)
                    claims.Add(new Claim("EmpId", userResp.User.EmpId.ToString()));

                var roles = userResp.User.RoleName
                             .Split(',', StringSplitOptions.RemoveEmptyEntries)
                             .Select(r => r.Trim())
                             .Distinct()
                             .ToList();

                foreach (var role in roles)
                    claims.Add(new Claim(ClaimTypes.Role, role));

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Sign-in với cookie
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // ================================
                // 🔹 Lưu token vào session để gọi API
                // ================================
                HttpContext.Session.SetString("JwtToken", userResp.Token);

                // ================================
                // Redirect theo role
                // ================================
                if (roles.Contains("Admin"))
                    return RedirectToAction("Index", "AdminDashboard");

                if (roles.Contains("Manager"))
                    return RedirectToAction("Index", "EmployeeDashboard");

                if (roles.Contains("Employee"))
                    return RedirectToAction("Index", "EmployeeDashboard");

                // Role lạ → logout
                return RedirectToAction("Logout", "Auth",
                    new { message = "Tài khoản không hợp lệ hoặc không được cấp quyền." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi kết nối tới máy chủ API.");
                ViewBag.Error = "Không thể kết nối tới máy chủ.";
                return View(model);
            }
        }


        public IActionResult Logout(string? message = null)
        {
            HttpContext.Session.Clear();
            foreach (var cookie in Request.Cookies.Keys)
            {
                Response.Cookies.Delete(cookie);
            }
            if (!string.IsNullOrEmpty(message))
                TempData["Error"] = message;
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccessDenied() => View();
    }

    // ============================
    // DTO nhận phản hồi lỗi từ API
    // ============================
    public class ErrorResponse
    {
        public string Message { get; set; } = "";
    }

    // DTO nhận phản hồi JWT + user info
    public class UserTokenResponse
    {
        public string Token { get; set; } = "";
        public UserResponse User { get; set; } = new UserResponse();
    }

    public class UserResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string RoleName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "";

        public Guid? EmpId { get; set; }
    }
}
