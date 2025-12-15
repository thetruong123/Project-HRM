using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class NotificationManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public NotificationManagerController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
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
            var token = HttpContext.Session.GetString("JwtToken"); // token phải hợp lệ
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK
        }
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            List<DepartmentViewModel> departments = new();
            List<EmployeeDto> employees = new();

            // 1️⃣ Lấy danh sách phòng ban
            var deptResponse = await client.GetAsync("api/departments/list-department?choice=0");

            var redirect = CheckAuth(deptResponse);
            if (redirect != null)
                return redirect;

            if (deptResponse.IsSuccessStatusCode)
            {
                var deptsJson = await deptResponse.Content.ReadAsStringAsync();
                departments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(deptsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
            else
            {
                TempData["Error"] = "Không thể tải phòng ban.";
            }

            ViewBag.Departments = departments;


            // 2️⃣ Lấy danh sách nhân viên
            var empResponse = await client.GetAsync("api/employees/list-employee");

            redirect = CheckAuth(empResponse);
            if (redirect != null)
                return redirect;

            if (empResponse.IsSuccessStatusCode)
            {
                var empsJson = await empResponse.Content.ReadAsStringAsync();
                employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
            else
            {
                TempData["Error"] = "Không thể tải danh sách nhân viên.";
            }

            ViewBag.Employees = employees;

            return View();
        }
    }
}
