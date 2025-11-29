using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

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

    }
}