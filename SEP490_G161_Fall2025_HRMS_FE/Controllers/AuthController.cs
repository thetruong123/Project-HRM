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
                client.BaseAddress = new Uri("https://localhost:7193/"); // Backend API

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("email", model.Email),
                    new KeyValuePair<string, string>("password", model.Password)
                });

                var response = await client.PostAsync("api/Users/login", content);
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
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

                    // Lưu session
                    HttpContext.Session.SetString("JwtToken", userResp.Token);
                    HttpContext.Session.SetString("UserRole", userResp.User.RoleName ?? "");
                    HttpContext.Session.SetString("UserName", userResp.User.Username ?? "");
                    if (userResp.User.EmpId != Guid.Empty)
                        HttpContext.Session.SetString("EmpId", userResp.User.EmpId.ToString());


                    // Redirect theo role
                    return userResp.User.RoleName switch
                    {
                        "Admin" => RedirectToAction("Index", "AdminDashboard"),
                        "Employee" => RedirectToAction("Index", "EmployeeDashboard"),
                        "Manager" => RedirectToAction("Index", "EmployeeDashboard"),
                        _ => RedirectToAction("Login", "Auth")
                    };
                }
                else
                {
                    // 🔹 Nếu backend trả message dạng { "message": "..." }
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi kết nối tới máy chủ API.");
                ViewBag.Error = "Không thể kết nối tới máy chủ.";
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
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
