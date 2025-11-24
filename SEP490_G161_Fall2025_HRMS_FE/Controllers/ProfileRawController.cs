using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class ProfileRawController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProfileRawController(IHttpClientFactory httpClientFactory)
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
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        // ================== INDEX ==================
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = GetAuthorizedClient();

                var response = await client.GetAsync("api/EmployeesProfileRaw/pending");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải danh sách yêu cầu!";
                    return View(new List<EmployeeProfileRawDto>());
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonSerializer.Deserialize<List<EmployeeProfileRawDto>>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(data ?? new List<EmployeeProfileRawDto>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return View(new List<EmployeeProfileRawDto>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/EmployeesProfileRaw/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không tìm thấy yêu cầu!";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<EmployeeProfileRawResponseDto>(
                    json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return View(data);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

    }
}
