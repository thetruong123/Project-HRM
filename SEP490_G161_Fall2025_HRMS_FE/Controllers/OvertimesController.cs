using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class OvertimesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<OvertimesController> _logger;
        private readonly IConfiguration _configuration;
        public OvertimesController(IHttpClientFactory httpClientFactory, ILogger<OvertimesController> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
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

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            return client;
        }

        /// <summary>
        /// Kiểm tra token hoặc quyền hạn
        /// </summary>
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK
        }

        // ===============================
        //           MAIN ACTIONS
        // ===============================


        [HttpGet]
        public async Task<IActionResult> ParentOvertimeList()
        {
            try
            {
                var client = GetAuthorizedClient();

                // 🔹 Lấy EmpId từ Claims
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                    return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
                }

                var empId = Guid.Parse(empIdStr);

                // 🔹 1. Lấy thông tin nhân viên (để biết DepartmentId)
                var empResponse = await client.GetAsync($"api/Employees/get-employee/{empId}");
                var authCheck = CheckAuth(empResponse);
                if (authCheck != null) return authCheck;
                if (!empResponse.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"Không lấy được thông tin nhân viên. Status: {empResponse.StatusCode}";
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var empJson = await empResponse.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var empData = JsonSerializer.Deserialize<EmployeeDto>(empJson, options);

                if (empData == null)
                {
                    ViewBag.Error = "Dữ liệu nhân viên không hợp lệ!";
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var departmentId = empData.DeptId;

                // 🔹 2. Lấy nhân viên trong phòng (combobox)
                var empByDepResponse = await client.GetAsync($"api/Employees/dept-heads/by-dept/{departmentId}");
                authCheck = CheckAuth(empByDepResponse);
                if (authCheck != null) return authCheck;
                if (empByDepResponse.IsSuccessStatusCode)
                {
                    var empByDepJson = await empByDepResponse.Content.ReadAsStringAsync();
                    ViewBag.Employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empByDepJson, options);
                }
                else
                {
                    ViewBag.Employees = new List<EmployeeDto>();
                }

                // 🔹 3. Gọi API lấy yêu cầu OT của các trưởng phòng con
                var response = await client.GetAsync($"api/OvertimeRequests/by-parent-dept-head/{departmentId}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonString, options);

                    TempData["OvertimeRequests"] = JsonSerializer.Serialize(data);
                    return View(data);
                }

                ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(new List<OvertimeRequestResponseDto>());
        }

        [HttpGet]
        public async Task<IActionResult> MyOvertimeRecord()
        {
            // Lấy EmpId từ Claims
            var empIdStr = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr))
            {
                ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                return View(new List<OvertimeRecordDto>());
            }

            try
            {
                var empId = Guid.Parse(empIdStr);
                var client = GetAuthorizedClient();

                // Gọi API lấy OT theo EmpId
                var response = await client.GetAsync($"api/OvertimeRecord/by-emp/{empId}");
                var authCheck = CheckAuth(response);
                if (authCheck != null) return authCheck;
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                    return View(new List<OvertimeRecordDto>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return View(data ?? new List<OvertimeRecordDto>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(new List<OvertimeRecordDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> DirectorOvertimeList()
        {
            try
            {
                var client = GetAuthorizedClient();

                // 🔹 Lấy EmpId từ Claims
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                    return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
                }

                // Không cần parse empId vì không dùng trong logic
                // var empId = Guid.Parse(empIdStr);

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                // 🔹 1. Lấy toàn bộ dept-heads cho combobox
                var empByDepResponse = await client.GetAsync("api/Employees/dept-heads");
                var authCheck = CheckAuth(empByDepResponse);
                if (authCheck != null) return authCheck;
                if (empByDepResponse.IsSuccessStatusCode)
                {
                    var empJson = await empByDepResponse.Content.ReadAsStringAsync();
                    ViewBag.Employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empJson, options);
                }
                else
                {
                    ViewBag.Employees = new List<EmployeeDto>();
                }

                // 🔹 2. Lấy danh sách request dành riêng cho director
                var response = await client.GetAsync("api/OvertimeRequests/for-director");
                 authCheck = CheckAuth(response);
                if (authCheck != null) return authCheck;
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonString, options);

                    TempData["OvertimeRequests"] = JsonSerializer.Serialize(data);
                    return View(data);
                }

                ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(new List<OvertimeRequestResponseDto>());
        }

        [HttpGet]
        public IActionResult OvertimesRequest()
        {
            var empIdStr = User.FindFirst("EmpId")?.Value;

            if (string.IsNullOrEmpty(empIdStr))
                ViewBag.Error = "Không tìm thấy EmpId trong token!";

            ViewBag.EmpId = empIdStr;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> OvertimeRecord()
        {
            var client = GetAuthorizedClient();
            var empIdStr = User.FindFirst("EmpId")?.Value;

            if (string.IsNullOrEmpty(empIdStr))
                return View(new List<OvertimeRecordDto>());

            var empId = Guid.Parse(empIdStr);

            var response = await client.GetAsync($"api/OvertimeRecord/by-approver/{empId}");

            var authCheck = CheckAuth(response);
            if (authCheck != null) return authCheck;

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(new List<OvertimeRecordDto>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(data ?? new List<OvertimeRecordDto>());
        }

        [HttpPost]
        public async Task<IActionResult> OvertimesRequest(OvertimeRequestCreateDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Dữ liệu không hợp lệ!";
                return View(model);
            }

            var client = GetAuthorizedClient();
            var body = new StringContent(JsonSerializer.Serialize(model),
                Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/OvertimeRequests/add-overtime-request", body);

            var authCheck = CheckAuth(response);
            if (authCheck != null) return authCheck;

            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Success = "Đăng ký tăng ca thành công!";
                return View();
            }

            ViewBag.Error = json;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> OvertimesRequestHistory()
        {
            var empId = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empId))
                return View(new List<OvertimeRequestResponseDto>());

            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"api/OvertimeRequests/by-employee/{empId}");

            var authCheck = CheckAuth(response);
            if (authCheck != null) return authCheck;

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(data ?? new List<OvertimeRequestResponseDto>());
        }

        // ===============================
        //       MANAGER LIST
        // ===============================

        [HttpGet]
        public async Task<IActionResult> ManagerOvertimeList()
        {
            try
            {
                var client = GetAuthorizedClient();

                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                    return View(new List<OvertimeRequestResponseDto>());

                Guid empId = Guid.Parse(empIdStr);

                // Lấy thông tin Employee
                var empResponse = await client.GetAsync($"api/Employees/get-employee/{empId}");
                var authCheck1 = CheckAuth(empResponse);
                if (authCheck1 != null) return authCheck1;

                var empJson = await empResponse.Content.ReadAsStringAsync();
                var empData = JsonSerializer.Deserialize<EmployeeDto>(empJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (empData?.DeptId == null)
                {
                    ViewBag.Error = "Không xác định được phòng ban.";
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var deptId = empData.DeptId.Value;

                // API lấy request của phòng
                var response = await client.GetAsync($"api/OvertimeRequests/by-dept-head?currentEmpId={empId}");
                var authCheck2 = CheckAuth(response);
                if (authCheck2 != null) return authCheck2;

                List<OvertimeRequestResponseDto> overtimeRequests = new();

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    overtimeRequests = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                // List employees trong phòng
                var empByDeptResponse = await client.GetAsync($"api/Employees/get-employee-by-dep/{deptId}");
                if (empByDeptResponse.IsSuccessStatusCode)
                {
                    var empListJson = await empByDeptResponse.Content.ReadAsStringAsync();
                    ViewBag.Employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empListJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return View(overtimeRequests);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<OvertimeRequestResponseDto>());
            }
        }

        // ===============================
        // APPROVE / REJECT
        // ===============================

        [HttpPost]
        public async Task<IActionResult> ApproveRequest(int requestId, decimal hours, decimal rate)
        {
            var client = GetAuthorizedClient();
            var empIdClaim = User.FindFirst("EmpId")?.Value;

            if (empIdClaim == null)
                return Json(new { success = false, message = "Không tìm thấy EmpId!" });

            var payload = new OvertimeRequestApproveDto
            {
                RequestId = requestId,
                Hours = hours,
                Rate = rate,
                ApproverId = Guid.Parse(empIdClaim)
            };

            var body = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/OvertimeRequests/approve-overtime-request", body);

            var authCheck = CheckAuth(response);
            if (authCheck != null) return authCheck;

            if (response.IsSuccessStatusCode)
                return Json(new { success = true, message = "Đã duyệt!" });

            return Json(new { success = false, message = await response.Content.ReadAsStringAsync() });
        }

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int requestId, string reason)
        {
            var client = GetAuthorizedClient();
            var empIdClaim = User.FindFirst("EmpId")?.Value;

            if (empIdClaim == null)
                return Json(new { success = false, message = "Không tìm thấy EmpId!" });

            var payload = new OvertimeRequestRejectDto
            {
                RequestId = requestId,
                RejectReason = reason,
                ApproverId = Guid.Parse(empIdClaim)
            };

            var body = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/OvertimeRequests/reject-overtime-request", body);

            var authCheck = CheckAuth(response);
            if (authCheck != null) return authCheck;

            if (response.IsSuccessStatusCode)
                return Json(new { success = true, message = "Đã từ chối!" });

            return Json(new { success = false, message = await response.Content.ReadAsStringAsync() });
        }

        [HttpPost]
        public async Task<IActionResult> CreateManualRecord(Guid empId, DateOnly otDate, decimal hours, decimal rate)
        {
            var empIdClaim = User.FindFirst("EmpId")?.Value;

            if (empIdClaim == null)
                return Json(new { success = false, message = "Không tìm thấy EmpId!" });
            try
            {
                var client = GetAuthorizedClient();

               

                var payload = new OvertimeRecordManualCreateDto
                {
                    EmpId = empId,
                    OtDate = otDate,
                    Hours = hours,
                    Rate = rate,
                    ApproveId = Guid.Parse(empIdClaim)
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(payload),
                    Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/OvertimeRequests/create-manual-record", jsonContent);

                var respText = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                    return Json(new { success = true, message = "Đã tạo bản ghi công thành công!" });

                return Json(new { success = false, message = respText });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo manual OT");

                return Json(new { success = false, message = "Lỗi server khi tạo manual OT" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListOvertimeRecord()
        {
            try
            {
                var client = GetAuthorizedClient();

                // Gọi API: [GET] api/OvertimeRecord/all
                var response = await client.GetAsync("api/OvertimeRecord/all");

                var authCheck = CheckAuth(response);
                if (authCheck != null) return authCheck;

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = await response.Content.ReadAsStringAsync();
                    return View(new List<OvertimeRecordDto>());
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return View(data ?? new List<OvertimeRecordDto>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi tải dữ liệu: " + ex.Message;
                return View(new List<OvertimeRecordDto>());
            }
        }



    }
}
