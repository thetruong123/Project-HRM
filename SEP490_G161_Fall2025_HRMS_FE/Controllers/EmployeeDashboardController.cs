using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text.Json;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class EmployeeDashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public EmployeeDashboardController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:InternalUrl"] ?? _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            var token = HttpContext.Session.GetString("JwtToken"); // lấy token từ session
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        public async Task<IActionResult> Index()
        {
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr))
            {
                TempData["Error"] = "Không tìm thấy thông tin nhân viên.";
                return View();
            }

            if (!Guid.TryParse(empIdStr, out var empId))
            {
                TempData["Error"] = "EmpId không hợp lệ.";
                return View();
            }

            try
            {
                var client = GetAuthorizedClient();

                // 1️⃣ Lấy thông tin nhân viên
                var empResponse = await client.GetAsync($"api/Employees/get-employee/{empId}");
                if (!empResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải thông tin nhân viên.";
                    return View();
                }
                var empJson = await empResponse.Content.ReadAsStringAsync();
                var employee = JsonSerializer.Deserialize<EmployeeDto>(empJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // 2️⃣ Lấy OT hôm nay
                var otResponse = await client.GetAsync($"api/OvertimeRecord/by-emp/today/{empId}");
                List<OvertimeRecordDto> otToday = new();
                if (otResponse.IsSuccessStatusCode)
                {
                    var otJson = await otResponse.Content.ReadAsStringAsync();
                    otToday = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(otJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                // 3️⃣ Tạo ViewModel truyền xuống View
                var model = new EmployeeDashboardViewModel
                {
                    Employee = employee,
                    TodayOvertimes = otToday
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View();
            }
        }

    }
}
