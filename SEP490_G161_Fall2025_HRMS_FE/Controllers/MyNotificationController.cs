using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class MyNotificationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public MyNotificationController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        /// <summary>
        /// Nếu API trả 401/403 → Redirect ngay, không chạy tiếp Controller
        /// </summary>
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK
        }

        // ================================
        // XEM CHI TIẾT THÔNG BÁO
        // ================================
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var client = GetAuthorizedClient();

            // Lấy empId từ claim
            var empClaim = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            Guid? empId = Guid.TryParse(empClaim, out var parsed) ? parsed : (Guid?)null;

            var url = $"api/Notifications/{id}";
            if (empId.HasValue)
                url += $"?empId={empId.Value}";

            var response = await client.GetAsync(url);

            // 🔥 Kiểm tra quyền
            var auth = CheckAuth(response);
            if (auth != null) return auth;

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể tải thông báo.";
                return RedirectToAction("MyNotification");
            }

            var json = await response.Content.ReadAsStringAsync();
            var noti = JsonSerializer.Deserialize<NotificationDetailViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (noti == null) return NotFound();

            return View(noti);
        }

        // ================================
        // TRANG LIST THÔNG BÁO CỦA TÔI
        // ================================
        [HttpGet]
        public async Task<IActionResult> MyNotification()
        {
            var client = GetAuthorizedClient();

            // 🔹 Lấy EmpId từ Claim
            var empClaim = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (!Guid.TryParse(empClaim, out var empId))
            {
                TempData["Error"] = "Không xác định được nhân viên!";
                return View();
            }

            // 🔹 Lấy thông tin nhân viên
            var empRes = await client.GetAsync($"api/employees/get-employee/{empId}");
            var authCheck = CheckAuth(empRes);
            if (authCheck != null) return authCheck;

            if (!empRes.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể tải dữ liệu nhân viên!";
                return View();
            }

            var employee = JsonSerializer.Deserialize<EmployeeDto>(
                await empRes.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (employee == null || employee.DeptId == null)
            {
                TempData["Error"] = "Nhân viên không thuộc phòng ban nào!";
                return View();
            }

            int deptId = employee.DeptId.Value;
            ViewBag.DeptId = deptId;

            // 🔹 Chỉ lấy 1 phòng ban của nhân viên
            DepartmentViewModel? department = null;

            var deptRes = await client.GetAsync($"api/departments/get-department/{deptId}");
            authCheck = CheckAuth(deptRes);
            if (authCheck != null) return authCheck;

            if (deptRes.IsSuccessStatusCode)
            {
                department = JsonSerializer.Deserialize<DepartmentViewModel>(
                    await deptRes.Content.ReadAsStringAsync(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
            }

            ViewBag.Departments = department != null
                ? new List<DepartmentViewModel> { department }
                : new List<DepartmentViewModel>();

            // 🔹 Lấy tất cả nhân viên trong phòng ban
            List<EmployeeDto> employees = new();
            var empListRes = await client.GetAsync($"api/employees/get-employee-by-dep/{deptId}");

            authCheck = CheckAuth(empListRes);
            if (authCheck != null) return authCheck;

            if (empListRes.IsSuccessStatusCode)
            {
                employees = JsonSerializer.Deserialize<List<EmployeeDto>>(
                    await empListRes.Content.ReadAsStringAsync(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new();
            }

            ViewBag.Employees = employees;

            return View();
        }
    }
}
