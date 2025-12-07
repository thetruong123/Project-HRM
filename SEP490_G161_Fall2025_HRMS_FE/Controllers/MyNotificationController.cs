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

        public MyNotificationController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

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

        // Index now requests detail API and passes empId from claims as query parameter when available
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var client = GetAuthorizedClient();

            Guid? empId = null;
            var empClaim = User?.Claims?.FirstOrDefault(c =>
                c.Type.Equals("EmpId", StringComparison.OrdinalIgnoreCase))?.Value;

            if (Guid.TryParse(empClaim, out var parsedEmpId))
                empId = parsedEmpId;

            var url = $"api/Notifications/{id}";
            if (empId.HasValue)
                url += $"?empId={empId.Value}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                TempData["Error"] = "Không thể tải thông báo. Vui lòng thử lại.";
                return RedirectToAction("Index");
            }

            var json = await response.Content.ReadAsStringAsync();
            var noti = JsonSerializer.Deserialize<NotificationDetailViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (noti == null) return NotFound();

            return View(noti);
        }

        [HttpGet]
        public async Task<IActionResult> MyNotification()
        {
            var client = GetAuthorizedClient();

            // 🔹 Lấy EmpId từ Claim
            var empClaim = User?.Claims?.FirstOrDefault(c =>
                c.Type.Equals("EmpId", StringComparison.OrdinalIgnoreCase))?.Value;

            if (!Guid.TryParse(empClaim, out var empId))
            {
                TempData["Error"] = "Không xác định được nhân viên!";
                return View();
            }

            // 🔹 Gọi API lấy thông tin nhân viên
            var empRes = await client.GetAsync($"api/employees/get-employee/{empId}");
            if (!empRes.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể lấy thông tin nhân viên!";
                return View();
            }

            var empJson = await empRes.Content.ReadAsStringAsync();
            var employee = JsonSerializer.Deserialize<EmployeeDto>(empJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (employee == null)
            {
                TempData["Error"] = "Không tìm thấy dữ liệu nhân viên!";
                return View();
            }

            if (employee.DeptId == null)
            {
                TempData["Error"] = "Nhân viên không thuộc phòng ban nào!";
                return View();
            }

            int deptId = employee.DeptId.Value;
            ViewBag.DeptId = deptId;

            // ✅ 🔥 Chỉ lấy đúng 1 phòng ban của nhân viên
            DepartmentViewModel? department = null;
            var deptResponse = await client.GetAsync($"api/departments/get-department/{deptId}");

            if (deptResponse.IsSuccessStatusCode)
            {
                var deptJson = await deptResponse.Content.ReadAsStringAsync();
                department = JsonSerializer.Deserialize<DepartmentViewModel>(deptJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            // ViewBag chỉ chứa 1 phòng ban duy nhất
            ViewBag.Departments = department != null
                ? new List<DepartmentViewModel> { department }
                : new List<DepartmentViewModel>();

            // 🔹 Lấy danh sách nhân viên trong phòng ban
            List<EmployeeDto> employees = new();
            var empListRes = await client.GetAsync($"api/employees/get-employee-by-dep/{deptId}");

            if (empListRes.IsSuccessStatusCode)
            {
                var empListJson = await empListRes.Content.ReadAsStringAsync();
                employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empListJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }

            ViewBag.Employees = employees;

            return View();
        }


    }
}