using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProfileController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public async Task<IActionResult> MyProfile()
        {
            var empId = HttpContext.Session.GetString("EmpId");
            EmployeeDto employee = null;

            if (!string.IsNullOrEmpty(empId))
            {
                try
                {
                    var client = GetAuthorizedClient();
                    var response = await client.GetAsync($"api/Employees/get-employee/{empId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        employee = JsonSerializer.Deserialize<EmployeeDto>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                    else
                    {
                        ViewBag.Error = "Không thể lấy thông tin nhân viên từ API";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = $"Lỗi khi gọi API: {ex.Message}";
                }
            }
            else
            {
                ViewBag.Error = "Chưa có EmpId trong session";
            }

            ViewBag.Employee = employee;
            return View();
        }
    }
}
