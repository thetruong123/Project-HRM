using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class MyCertificationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public MyCertificationController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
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
            var token = HttpContext.Session.GetString("JwtToken");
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
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK, không lỗi
        }

        // GET: /MyCertification
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Lấy EmpId từ claim
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr) || !Guid.TryParse(empIdStr, out Guid empId))
            {
                return RedirectToAction("Login", "Account"); // hoặc xử lý lỗi phù hợp
            }

            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"api/EmployeesCertification/list?empId={empId}");
            var redirect = CheckAuth(response);
            if (redirect != null) return redirect;
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Không thể lấy danh sách chứng chỉ.";
                return View(new List<EmployeeCertificationDtos>());
            }

            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var certs = JsonSerializer.Deserialize<IEnumerable<EmployeeCertificationDtos>>(content, options);

            return View(certs);
        }

        [HttpGet]
        public async Task<IActionResult> MyCertificationRequest()
        {
            try
            {
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    TempData["Error"] = "Phiên đăng nhập đã hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/EmployeeCertificationRaw/employee/{empIdStr}");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải danh sách yêu cầu chứng chỉ.";
                    return View(new List<EmployeeCertificationRawResponseDto>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var certifications = JsonSerializer.Deserialize<List<EmployeeCertificationRawResponseDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<EmployeeCertificationRawResponseDto>();

                return View(certifications);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return View(new List<EmployeeCertificationRawResponseDto>());
            }
        }

    }
}
