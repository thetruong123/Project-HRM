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

    }
}
