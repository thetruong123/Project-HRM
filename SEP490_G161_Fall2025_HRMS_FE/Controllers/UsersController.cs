using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class UsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Hàm tạo HttpClient với JWT token
        // Tạo HttpClient với JWT token từ session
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
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            // gọi API backend
            var response = await client.GetAsync("api/Users/users?status=Active");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Không thể tải danh sách user.";
                return View(null);
            }

            var json = await response.Content.ReadAsStringAsync();

            // deserialize về model User
            var users = System.Text.Json.JsonSerializer.Deserialize<List<User>>(json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(users);
        }

    }
}
