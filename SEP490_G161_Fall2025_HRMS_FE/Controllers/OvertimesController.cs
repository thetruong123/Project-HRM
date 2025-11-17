using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class OvertimesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OvertimesController(IHttpClientFactory httpClientFactory)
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

        [HttpGet]
        public IActionResult OvertimesRequest()
        {
            // Lấy EmpId từ session để điền vào form
            ViewBag.EmpId = HttpContext.Session.GetString("EmpId");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OvertimesRequest(OvertimeRequestCreateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = GetAuthorizedClient();
                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(model),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("api/OvertimeRequests/add-overtime-request", jsonContent);
                var jsonResult = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Trả thông báo trực tiếp qua ViewBag, không redirect
                    ViewBag.Success = "Đăng ký tăng ca thành công!";
                    return View();
                }
                else
                {
                    // Hiển thị lỗi API trả về
                    ViewBag.Error = jsonResult;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(model);
            }
        }
    }
}
