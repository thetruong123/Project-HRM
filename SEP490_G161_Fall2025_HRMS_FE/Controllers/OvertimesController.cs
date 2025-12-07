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



        public OvertimesController(IHttpClientFactory httpClientFactory, ILogger<OvertimesController> logger)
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
            var empIdStr = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr))
            {
                ViewBag.Error = "Không tìm thấy EmpId trong token!"; 
              
            }

            ViewBag.EmpId = empIdStr;
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> OvertimeRecord()
        {
            try
            {
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    ViewBag.Error = "Không tìm thấy thông tin nhân viên trong token.";
                    return View(new List<OvertimeRecordDto>());
                }

                var empId = Guid.Parse(empIdStr);

                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/OvertimeRecord/by-approver/{empId}");
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"API trả về lỗi: {response.StatusCode} - {error}";
                    return View(new List<OvertimeRecordDto>());
                }

                var jsonResult = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(jsonResult, options);

                return View(data ?? new List<OvertimeRecordDto>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(new List<OvertimeRecordDto>());
            }
        }


        [HttpPost]
        public async Task<IActionResult> OvertimesRequest(OvertimeRequestCreateDto model)
        {
            // Log ModelState
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                
                ViewBag.Error = "Model invalid: " + errors;
                return View(model);
            }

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
                    ViewBag.Success = "Đăng ký tăng ca thành công!";
                    return View();
                }
                else
                {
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


        [HttpGet]
        public async Task<IActionResult> OvertimesRequestHistory()
        {
            var empId = User.FindFirst("EmpId")?.Value;


            if (string.IsNullOrEmpty(empId))
            {
                ViewBag.Error = "Không tìm thấy thông tin nhân viên trong session.";
                return View(new List<OvertimeRequestResponseDto>());
            }

            try
            {
                var client = GetAuthorizedClient();

                var response = await client.GetAsync($"api/OvertimeRequests/by-employee/{empId}");
                var jsonResult = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = jsonResult;
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonResult, options);

                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(new List<OvertimeRequestResponseDto>());
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateOvertimeRequest(OvertimeRequestUpdateDto dto)
        {
            var empIdStr = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr))
            {
                ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
            }

            dto.EmpId = Guid.Parse(empIdStr);

            try
            {
                // Chuyển UpdateDto sang CreateDto để gọi API
                var apiDto = new OvertimeRequestCreateDto
                {
                    EmpId = dto.EmpId,
                    OtDate = dto.OtDate,
                    Reason = dto.Reason
                };

                var client = GetAuthorizedClient();
                var jsonContent = new StringContent(JsonSerializer.Serialize(apiDto), Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/OvertimeRequests/update/{dto.OtId}", jsonContent);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = result;
                }
                else
                {
                    ViewBag.Success = "Cập nhật thành công!";
                }

                // Lấy lại danh sách
                var empRequestsResponse = await client.GetAsync($"api/OvertimeRequests/by-employee/{dto.EmpId}");
                var empRequestsJson = await empRequestsResponse.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(empRequestsJson, options);

                return View("OvertimesRequestHistory", data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> ManagerOvertimeList()
        {
            try
            {
                var client = GetAuthorizedClient();

                // Lấy EmpId từ Claims
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                    return View(new List<OvertimeRequestResponseDto>());
                }
                var empId = Guid.Parse(empIdStr);

                // 1️⃣ Lấy thông tin nhân viên để lấy DeptId
                var empResponse = await client.GetAsync($"api/Employees/get-employee/{empId}");
                if (!empResponse.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"Không lấy được thông tin nhân viên. Status: {empResponse.StatusCode}";
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var empJson = await empResponse.Content.ReadAsStringAsync();
                var empData = JsonSerializer.Deserialize<EmployeeDto>(empJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (empData == null || empData.DeptId == null)
                {
                    ViewBag.Error = "Không xác định được phòng của nhân viên.";
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var deptId = empData.DeptId.Value;

                // 2️⃣ Lấy danh sách OT request của phòng do trưởng phòng quản lý
                var response = await client.GetAsync($"api/OvertimeRequests/by-dept-head?currentEmpId={empId}");
                List<OvertimeRequestResponseDto> overtimeRequests = new List<OvertimeRequestResponseDto>();
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    overtimeRequests = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonString,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                // 3️⃣ Lấy danh sách nhân viên trong phòng để tạo combobox
                var empByDepResponse = await client.GetAsync($"api/Employees/get-employee-by-dep/{deptId}");
                if (empByDepResponse.IsSuccessStatusCode)
                {
                    var empByDepJson = await empByDepResponse.Content.ReadAsStringAsync();
                    ViewBag.Employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empByDepJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    ViewBag.Employees = new List<EmployeeDto>();
                }

                return View(overtimeRequests);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<OvertimeRequestResponseDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> ParentOvertimeList()
        {
            try
            {
                var client = GetAuthorizedClient();

                // Lấy EmpId từ Claims
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                    return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
                }
                var empId = Guid.Parse(empIdStr);

                // 🔹 1. Lấy thông tin nhân viên để biết DepartmentId
                var empResponse = await client.GetAsync($"api/Employees/get-employee/{empId}");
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

                var departmentId = empData.DeptId; // Lấy DepartmentId
                var empByDepResponse = await client.GetAsync($"api/Employees/dept-heads/by-dept/{departmentId}");
                if (empByDepResponse.IsSuccessStatusCode)
                {
                    var empByDepJson = await empByDepResponse.Content.ReadAsStringAsync();
                    ViewBag.Employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empByDepJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    ViewBag.Employees = new List<EmployeeDto>();
                }
                // 🔹 2. Gọi API lấy danh sách request của trưởng phòng con theo DepartmentId
                var response = await client.GetAsync($"api/OvertimeRequests/by-parent-dept-head/{departmentId}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonString, options);

                    TempData["OvertimeRequests"] = JsonSerializer.Serialize(data);

                    return View(data);
                }
                else
                {
                    ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(new List<OvertimeRequestResponseDto>());
        }
        [HttpGet]
        public async Task<IActionResult> DirectorOvertimeList()
        {
            try
            {
                var client = GetAuthorizedClient();

                // Lấy EmpId từ Claims
                var empIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(empIdStr))
                {
                    ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                    return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
                }
                var empId = Guid.Parse(empIdStr);
                // 3️⃣ Lấy danh sách nhân viên trong phòng để tạo combobox
                var empByDepResponse = await client.GetAsync($"api/Employees/dept-heads");
                if (empByDepResponse.IsSuccessStatusCode)
                {
                    var empByDepJson = await empByDepResponse.Content.ReadAsStringAsync();
                    ViewBag.Employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empByDepJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    ViewBag.Employees = new List<EmployeeDto>();
                }
                // Gọi API lấy danh sách request của trưởng phòng
                var response = await client.GetAsync($"api/OvertimeRequests/for-director");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonString, options);

                    // Lưu vào TempData (serialize sang JSON)
                    TempData["OvertimeRequests"] = JsonSerializer.Serialize(data);

                    // Lọc bớt chỉ hiện Pending (tuỳ nhu cầu)
                    return View(data);
                }
                else
                {
                    ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View(new List<OvertimeRequestResponseDto>());
        }

        // 2. Xử lý Duyệt (Gọi API)
        [HttpPost]
		public async Task<IActionResult> ApproveRequest(int requestId, decimal hours, decimal rate)
		{
			try
			{
				var client = GetAuthorizedClient();

                var empIdClaim = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
                if (empIdClaim == null)
                    return Json(new { success = false, message = "Không tìm thấy EmpId trong token!" });

                var approverId = Guid.Parse(empIdClaim);
                var payload = new OvertimeRequestApproveDto
				{
					RequestId = requestId,
					Hours = hours,
					Rate = rate,
                    ApproverId = approverId
                };

				var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
				var response = await client.PostAsync("api/OvertimeRequests/approve-overtime-request", jsonContent);

				if (response.IsSuccessStatusCode)
				{
					return Json(new { success = true, message = "Đã duyệt và ghi công thành công!" });
				}
				else
				{
					var error = await response.Content.ReadAsStringAsync();
					return Json(new { success = false, message = error });
				}
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = ex.Message });
			}
		}

        // 3. Xử lý Từ chối (Gọi API)
        [HttpPost]
        public async Task<IActionResult> RejectRequest(int requestId, string reason)
        {
            try
            {
                var client = GetAuthorizedClient();

                // Lấy EmpId của người từ chối từ Claims
                var empIdClaim = User.FindFirst("EmpId")?.Value;
                if (empIdClaim == null)
                    return Json(new { success = false, message = "Không tìm thấy EmpId trong token!" });

                var approverId = Guid.Parse(empIdClaim);

                var payload = new OvertimeRequestRejectDto
                {
                    RequestId = requestId,
                    RejectReason = reason,
                    ApproverId = approverId // thêm vào payload
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("api/OvertimeRequests/reject-overtime-request", jsonContent);

                if (response.IsSuccessStatusCode)
                    return Json(new { success = true, message = "Đã từ chối yêu cầu." });
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = error });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // 4. Tạo tăng ca thủ công (Manual Create)
        [HttpPost]
		public async Task<IActionResult> CreateManualRecord(Guid empId, DateOnly otDate, decimal hours, decimal rate)
		{
			try
			{
				var client = GetAuthorizedClient();
                var empIdClaim = User.FindFirst("EmpId")?.Value;
                if (empIdClaim == null)
                    return Json(new { success = false, message = "Không tìm thấy EmpId trong token!" });

                var approverId = Guid.Parse(empIdClaim);
                var payload = new OvertimeRecordManualCreateDto
				{
					EmpId = empId,
					OtDate = otDate,
					Hours = hours,
					Rate = rate,
                    ApproveId = approverId
                };

				var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
				var response = await client.PostAsync("api/OvertimeRequests/create-manual-record", jsonContent);

				if (response.IsSuccessStatusCode)
					return Json(new { success = true, message = "Đã tạo bản ghi công thành công!" });
				else
					return Json(new { success = false, message = await response.Content.ReadAsStringAsync() });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = ex.Message });
			}
		}

        [HttpGet]
        public IActionResult OvertimesRecord()
        {
            return View();

        }

        [HttpGet]
        public async Task<IActionResult> MyOvertimeRecord()
        {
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
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                    return View(new List<OvertimeRecordDto>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return View(data ?? new List<OvertimeRecordDto>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(new List<OvertimeRecordDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListOvertimeRecord()
        {
            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync("api/OvertimeRecord/all");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                    return View(new List<OvertimeRecordDto>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<List<OvertimeRecordDto>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return View(data ?? new List<OvertimeRecordDto>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(new List<OvertimeRecordDto>());
            }

        }
    }
}
