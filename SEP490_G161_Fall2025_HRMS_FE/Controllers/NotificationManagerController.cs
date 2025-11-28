using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class NotificationManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NotificationManagerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

            var token = HttpContext.Session.GetString("JwtToken"); // token phải hợp lệ
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            List<DepartmentViewModel> departments = new();
            List<EmployeeDto> employees = new();

            // Lấy danh sách phòng ban
            var deptResponse = await client.GetAsync("api/departments/list-department?choice=0");
            if (deptResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                deptResponse.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                TempData["Error"] = "Bạn không có quyền truy cập phòng ban!";
                ViewBag.Departments = new List<DepartmentViewModel>();
            }
            else if (deptResponse.IsSuccessStatusCode)
            {
                var deptsJson = await deptResponse.Content.ReadAsStringAsync();
                departments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(deptsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentViewModel>();
            }

            ViewBag.Departments = departments;

            // Lấy danh sách nhân viên
            var empResponse = await client.GetAsync("api/employees/list-employee");
            if (empResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                empResponse.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                TempData["Error"] = "Bạn không có quyền truy cập nhân viên!";
                ViewBag.Employees = new List<EmployeeDto>();
            }
            else if (empResponse.IsSuccessStatusCode)
            {
                var empsJson = await empResponse.Content.ReadAsStringAsync();
                employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeDto>();
            }

            ViewBag.Employees = employees;

            return View();
        }
    }
}
