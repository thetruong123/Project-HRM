using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ProfileController> _logger;
        private readonly IConfiguration _configuration;
        public ProfileController(IHttpClientFactory httpClientFactory, ILogger<ProfileController> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        // =============================
        // TẠO CLIENT CÓ ĐÍNH KÈM JWT (lấy từ session)
        // =============================
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";

            client.BaseAddress = new Uri(baseUrl);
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
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK
        }
        // =============================
        // GET /profile/myprofile
        // =============================
        [HttpGet]
        public async Task<IActionResult> MyProfile()
        {
            var empIdStr = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr))
            {
                TempData["Error"] = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "Auth");
            }

            EmployeeDetailsDto employee = null;

            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/Employees/get-employee/{empIdStr}");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["Error"] = "Phiên đăng nhập hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    employee = JsonSerializer.Deserialize<EmployeeDetailsDto>(json,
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
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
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
                    return RedirectToAction("MyProfileRequest");
                }
                else
                {
                    var doc = JsonDocument.Parse(jsonResult);
                    string message = "API trả về lỗi!";
                    if (doc.RootElement.TryGetProperty("message", out var msg))
                        message = msg.GetString();

                    TempData["Error"] = message;
                    return RedirectToAction("MyProfileRequest");
                    
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra " + ex.Message;
                return RedirectToAction("MyProfileRequest");
            }
        }


        [HttpGet]
        public async Task<IActionResult> MyProfileRequest()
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
                
                var response = await client.GetAsync($"api/EmployeesProfileRaw/my-profile-request?empId={empIdStr}");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải danh sách yêu cầu.";
                    return View(new List<MyProfileRawDto>());
                }

                var json = await response.Content.ReadAsStringAsync();

                // Log JSON ra terminal để debug
                _logger.LogInformation("JSON trả về từ API: {Json}", json);

                // Deserialize JSON thành List<MyProfileRawDto>
                var myProfileRequests = JsonSerializer.Deserialize<List<MyProfileRawDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<MyProfileRawDto>();

                // Log số lượng object nhận được
                _logger.LogInformation("Số lượng yêu cầu nhận được: {Count}", myProfileRequests.Count);

                return View(myProfileRequests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi FE khi gọi MyProfileRequest");
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return View(new List<MyProfileRawDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> MyRequestDetail(int id)
        {
            try
            {
                var client = GetAuthorizedClient();

                // 🔹 1. Gọi API lấy request detail
                var response = await client.GetAsync($"api/EmployeesProfileRaw/{id}");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải chi tiết yêu cầu.";
                    return RedirectToAction("MyProfileRequest");
                }

                var jsonRequest = await response.Content.ReadAsStringAsync();

                var dto = JsonSerializer.Deserialize<MyProfileRawDto>(
                    jsonRequest,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (dto == null)
                {
                    TempData["Error"] = "Không tìm thấy yêu cầu.";
                    return RedirectToAction("MyProfileRequest");
                }

                // 🔹 2. Lấy EmpId từ claim
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    TempData["Error"] = "Phiên đăng nhập hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                // 🔹 3. Gọi API lấy dữ liệu employee hiện tại (thông tin cũ)
                var responseOld = await client.GetAsync($"api/Employees/get-employee/{empIdStr}");
                redirect = CheckAuth(responseOld);
                if (redirect != null) return redirect;
                if (!responseOld.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải thông tin cũ.";
                    return View(dto);
                }

                var jsonOld = await responseOld.Content.ReadAsStringAsync();
                var oldEmployee = JsonSerializer.Deserialize<EmployeeDto>(
                    jsonOld,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                // 🔹 4. Gửi thông tin cũ qua ViewBag
                ViewBag.OldEmployee = oldEmployee;

                return View(dto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return RedirectToAction("MyProfileRequest");
            }
        }


        [HttpGet]
        public async Task<IActionResult> EditProfileRequest(int id)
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

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải dữ liệu yêu cầu.";
                    return RedirectToAction("MyProfileRequest");
                }

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonSerializer.Deserialize<MyProfileRawDto>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (dto == null)
                {
                    TempData["Error"] = "Không tìm thấy yêu cầu.";
                    return RedirectToAction("MyProfileRequest");
                }

                // Chỉ được sửa khi trạng thái Pending
                if (dto.Status != "Pending")
                {
                    TempData["Error"] = "Chỉ có thể chỉnh sửa yêu cầu đang chờ duyệt.";
                    return RedirectToAction("MyProfileRequest");
                }

                return View(dto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return RedirectToAction("MyProfileRequest");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditProfileRequest(MyProfileRawDto dto)
        {
            try
            {
                // Chỉ kiểm tra phiên đăng nhập, không cần gán EmpId
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    TempData["Error"] = "Phiên đăng nhập hết hạn.";
                    return RedirectToAction("Login", "Auth");
                }

                // Xử lý Dob string -> DateOnly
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
                    "application/json"
                );

                // CHỈ UPDATE THEO ID, KHÔNG GỬI EMPID
                var response = await client.PutAsync(
                    $"api/EmployeesProfileRaw/update/{dto.Id}",
                    jsonContent
                );
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Cập nhật yêu cầu thành công!";
                    return RedirectToAction("MyRequestDetail", new { id = dto.Id });
                }
                else
                {
                    var doc = JsonDocument.Parse(json);
                    string message = doc.RootElement.TryGetProperty("message", out var msg)
                                    ? msg.GetString()
                                    : "API trả về lỗi.";

                    TempData["Error"] = message;
                    return View(dto);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                return View(dto);
            }
        }



    }

}

