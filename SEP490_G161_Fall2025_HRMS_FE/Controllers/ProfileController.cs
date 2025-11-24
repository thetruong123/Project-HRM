using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProfileController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // =============================
        // TẠO CLIENT CÓ ĐÍNH KÈM JWT (lấy từ session)
        // =============================
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Lấy token từ session
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        // =============================
        // GET /profile/myprofile
        // =============================
        public async Task<IActionResult> MyProfile()
        {
            // Lấy EmpId từ claim
            var empIdStr = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr))
            {
                TempData["Error"] = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "Auth");
            }

            EmployeeDto employee = null;

            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/Employees/get-employee/{empIdStr}");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["Error"] = "Phiên đăng nhập hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    employee = JsonSerializer.Deserialize<EmployeeDto>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    TempData["Error"] = "Không thể tải thông tin nhân viên.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
            }

            return View(employee);
        }

        // =============================
        // GET: /Profile/ProfileRequest
        // =============================
        [HttpGet]
        public IActionResult ProfileRequest()
        {
            return View(new EmployeeProfileRawCreateDto());
        }

        // =============================
        // POST: /Profile/ProfileRequest
        // =============================
        [HttpPost]
        public async Task<IActionResult> ProfileRequest(EmployeeProfileRawCreateDto dto)
        {
            try
            {
                // Lấy EmpId từ claim
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    TempData["Error"] = "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.";
                    return RedirectToAction("Login", "Auth");
                }

                if (dto.EmpId == Guid.Empty)
                    dto.EmpId = Guid.Parse(empIdStr);

                // Xử lý DOB
                var dobString = Request.Form["Dob"];
                if (!string.IsNullOrEmpty(dobString))
                {
                    if (DateOnly.TryParse(dobString, out var dob))
                        dto.Dob = dob;
                    else
                    {
                        TempData["Error"] = "Ngày sinh không hợp lệ.";
                        return View(dto);
                    }
                }

                var client = GetAuthorizedClient();
                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(dto),
                    Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync("api/EmployeesProfileRaw/create", jsonContent);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["Error"] = "Phiên đăng nhập đã hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                var jsonResult = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var doc = JsonDocument.Parse(jsonResult);
                    string message = "Gửi yêu cầu thành công!";
                    if (doc.RootElement.TryGetProperty("message", out var msg))
                        message = msg.GetString();

                    TempData["Success"] = message;
                    return RedirectToAction("MyProfile");
                }
                else
                {
                    var doc = JsonDocument.Parse(jsonResult);
                    string message = "API trả về lỗi!";
                    if (doc.RootElement.TryGetProperty("message", out var msg))
                        message = msg.GetString();

                    TempData["Error"] = message;
                    return RedirectToAction("MyProfile");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return RedirectToAction("MyProfile");
            }
        }
    }
}
