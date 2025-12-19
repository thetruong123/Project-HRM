using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class ProfileRawController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public ProfileRawController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        // =============================
        // CLIENT + JWT
        // =============================
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:InternalUrl"] ?? _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            var token = HttpContext.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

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
        // =============================
        // INDEX – danh sách yêu cầu pending
        // =============================
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync("api/EmployeesProfileRaw/pending");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                // Token expired → redirect login
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["Error"] = "Phiên đăng nhập hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // cố lấy message từ API
                    string errorMsg = "Không thể tải danh sách yêu cầu!";
                    try
                    {
                        var doc = JsonDocument.Parse(json);
                        if (doc.RootElement.TryGetProperty("message", out var msg))
                            errorMsg = msg.GetString();
                    }
                    catch { }

                    TempData["Error"] = errorMsg;
                    return View(new List<EmployeeProfileRawDto>());
                }

                var data = JsonSerializer.Deserialize<List<EmployeeProfileRawDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return View(data ?? new List<EmployeeProfileRawDto>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return View(new List<EmployeeProfileRawDto>());
            }
        }


        // =============================
        // DETAIL – xem chi tiết 1 yêu cầu
        // =============================
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/EmployeesProfileRaw/{id}");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["Error"] = "Phiên đăng nhập đã hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không tìm thấy yêu cầu!";
                    return RedirectToAction("Index");
                }

                var data = JsonSerializer.Deserialize<EmployeeProfileRawResponseDto>(
                    json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (data == null)
                {
                    TempData["Error"] = "Không thể tải dữ liệu!";
                    return RedirectToAction("Index");
                }

                // 🔹 Lấy thông tin nhân viên hiện tại (cũ) từ API
                var empResponse = await client.GetAsync($"api/Employees/get-employee/{data.EmpId}");
                redirect = CheckAuth(empResponse);
                if (redirect != null) return redirect;
                if (empResponse.IsSuccessStatusCode)
                {
                    var empJson = await empResponse.Content.ReadAsStringAsync();
                    var employee = JsonSerializer.Deserialize<EmployeeDto>(
                        empJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Lưu thông tin cũ vào ViewBag
                    ViewBag.OldProfile = employee;
                }

                // Reviewer Id
                ViewBag.ReviewerId = User.FindFirst("EmpId")?.Value;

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
