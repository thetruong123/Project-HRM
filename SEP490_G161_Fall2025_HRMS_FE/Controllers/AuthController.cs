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
        private readonly IConfiguration _configuration;

        public AuthController(IHttpClientFactory httpClientFactory, ILogger<AuthController> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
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
                // Use InternalUrl for server-side calls (from container to container)
                var baseUrl = _configuration["ApiSettings:InternalUrl"] ?? _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
                client.BaseAddress = new Uri(baseUrl);
                var content = new FormUrlEncodedContent(new[]
                {
            new KeyValuePair<string, string>("email", model.Email),
            new KeyValuePair<string, string>("password", model.Password)
        });

                var response = await client.PostAsync("api/Users/login", content);

                // 1. ĐỌC BODY TRƯỚC (QUAN TRỌNG): Đọc nội dung trả về dù thành công hay thất bại
                var jsonBody = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                // 2. XỬ LÝ LỖI TỪ API
                if (!response.IsSuccessStatusCode)
                {
                    // Mặc định: Coi nội dung trả về là thông báo lỗi (cho trường hợp API trả text thô)
                    string errorMessage = jsonBody;

                    // Nếu body rỗng, tự điền lỗi theo status code
                    if (string.IsNullOrWhiteSpace(errorMessage))
                    {
                        errorMessage = $"Lỗi hệ thống ({response.StatusCode})";
                    }
                    else
                    {
                        // Thử parse xem có phải JSON ErrorResponse không
                        try
                        {
                            var errorObj = JsonSerializer.Deserialize<ErrorResponse>(jsonBody, options);
                            // Nếu parse được và có message, dùng message đó
                            if (!string.IsNullOrEmpty(errorObj?.Message))
                            {
                                errorMessage = errorObj.Message;
                            }
                        }
                        catch
                        {
                            // Nếu lỗi parse JSON (do API trả về string thô), 
                            // thì giữ nguyên biến errorMessage = jsonBody ban đầu.
                        }
                    }

                    ViewBag.Error = errorMessage;
                    return View(model);
                }

                // ================================
                // 3. XỬ LÝ ĐĂNG NHẬP THÀNH CÔNG
                // ================================
                var userResp = JsonSerializer.Deserialize<UserTokenResponse>(jsonBody, options);

                if (userResp == null || string.IsNullOrEmpty(userResp.Token))
                {
                    ViewBag.Error = "Dữ liệu phản hồi từ server không hợp lệ.";
                    return View(model);
                }

                // Tạo claims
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

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Lưu Token
                HttpContext.Session.SetString("JwtToken", userResp.Token);

                // Redirect
                if (roles.Contains("Admin") || roles.Contains("BOD"))
                    return RedirectToAction("Index", "AdminDashboard");

                if (roles.Contains("Manager") || roles.Contains("Employee"))
                    return RedirectToAction("Index", "EmployeeDashboard");

                return RedirectToAction("Logout", "Auth", new { message = "Tài khoản không có quyền truy cập." });
            }
            catch (HttpRequestException ex)
            {
                // Lỗi này chỉ xảy ra khi không kết nối được tới Server (Server tắt, sai port...)
                _logger.LogError(ex, "Lỗi kết nối");
                ViewBag.Error = "Không thể kết nối tới máy chủ. Vui lòng thử lại sau.";
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi không xác định");
                ViewBag.Error = "Đã xảy ra lỗi hệ thống.";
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
