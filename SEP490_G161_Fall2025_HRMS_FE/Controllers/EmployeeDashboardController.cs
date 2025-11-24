using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class EmployeeDashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EmployeeDashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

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
            // 1️⃣ Lấy EmpId từ claim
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
                // 2️⃣ Gọi API lấy thông tin employee
                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/Employees/get-employee/{empId}");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải thông tin nhân viên.";
                    return View();
                }

                var json = await response.Content.ReadAsStringAsync();
                var employee = JsonSerializer.Deserialize<EmployeeDto>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // 3️⃣ Truyền thông tin employee xuống view
                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View();
            }
        }
    }
}
