using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using SEP490_G161_Fall2025_HRMS_FE.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class LeavesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LeavesController(IHttpClientFactory httpClientFactory)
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

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        // ======================================================
        // MANAGER: xem đơn <= 3 ngày
        // ======================================================
        [HttpGet]
        public async Task<IActionResult> Manager()
        {
            // Lấy empId từ claim
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr) || !Guid.TryParse(empIdStr, out Guid empId))
            {
                TempData["error"] = "Không xác định được nhân viên!";
                return RedirectToAction("Login", "Account");
            }

            var client = GetAuthorizedClient();
            int? deptId = null;
            try
            {
                var employee = await client.GetFromJsonAsync<EmployeeDto>($"api/Employees/get-employee/{empId}");
                if (employee != null)
                    deptId = employee.DeptId;
            }
            catch
            {
                TempData["error"] = "Không lấy được thông tin phòng ban!";
                return RedirectToAction("Index", "Home");
            }

            List<LeaveViewModel>? leaves;
            try
            {
                var url = $"api/leaves/by-dept-for-manager?deptId={deptId}&empId={empId}";
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    leaves = await response.Content.ReadFromJsonAsync<List<LeaveViewModel>>();
                    TempData["success"] = "Lấy danh sách đơn nghỉ thành công!";
                }
                else
                {
                    var apiMsg = await response.Content.ReadFromJsonAsync<ApiMessage>();
                    TempData["error"] = apiMsg?.message ?? "Lỗi khi lấy dữ liệu từ API!";
                    leaves = new List<LeaveViewModel>();
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi khi gọi API: " + ex.Message;
                leaves = new List<LeaveViewModel>();
            }

            var result = leaves.OrderByDescending(l => l.StartDate).ToList();
            return View(result);
        }


        [HttpGet]
        public async Task<IActionResult> ParentDepartment()
        {
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr) || !Guid.TryParse(empIdStr, out Guid empId))
            {
                TempData["error"] = "Không xác định được nhân viên!";
                return RedirectToAction("Login", "Account");
            }

            var client = GetAuthorizedClient();
            int? deptId = null;
            try
            {
                var employee = await client.GetFromJsonAsync<EmployeeDto>($"api/Employees/get-employee/{empId}");
                if (employee != null)
                    deptId = employee.DeptId;
            }
            catch
            {
                TempData["error"] = "Không lấy được thông tin phòng ban!";
                return RedirectToAction("Index", "Home");
            }

            List<LeaveViewModel>? leaves;
            try
            {
                var url = $"api/leaves/child-head-leaves/{deptId}";
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    leaves = await response.Content.ReadFromJsonAsync<List<LeaveViewModel>>();
                    TempData["success"] = "Lấy danh sách đơn nghỉ thành công!";
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();

                    try
                    {
                        var apiMsg = System.Text.Json.JsonSerializer.Deserialize<ApiMessage>(content);
                        TempData["error"] = apiMsg?.message ?? "Lỗi khi lấy dữ liệu từ API!";
                    }
                    catch
                    {
                        TempData["error"] = "Lỗi khi lấy dữ liệu từ API: " + content;
                    }

                    leaves = new List<LeaveViewModel>();
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Lỗi khi gọi API: " + ex.Message;
                leaves = new List<LeaveViewModel>();
            }


            var result = leaves.OrderByDescending(l => l.StartDate).ToList();
            return View(result);
        }



        // ======================================================
        // HR: xem đơn > 3 ngày + filter
        // ======================================================
        [HttpGet]
        public async Task<IActionResult> Hr()
        {
           

            return View();
        }

        // ======================================================
        // FORM gửi yêu cầu nghỉ
        // ======================================================
        [HttpGet]
        public IActionResult SendRequest()
        {
            return View();
        }

        // ======================================================
        // SUBMIT yêu cầu nghỉ -> gọi api/leaves/create
        // ======================================================
        [HttpPost]
        public async Task<IActionResult> SendRequest(CreateLeaveDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdStr) || !Guid.TryParse(empIdStr, out Guid empId))
            {
                TempData["error"] = "Không xác định được nhân viên!";
                return RedirectToAction("Login", "Account");
            }

            model.EmpId = empId;

            var client = GetAuthorizedClient();
            var response = await client.PostAsJsonAsync("api/Leaves/create", model);

            // Nếu thành công → đọc message API trả về
            if (response.IsSuccessStatusCode)
            {
                var apiMsg = await response.Content.ReadFromJsonAsync<ApiMessage>();
                TempData["success"] = apiMsg?.message ?? "Gửi yêu cầu nghỉ thành công!";

                return RedirectToAction("SendRequest");
            }

            // Nếu lỗi → đọc message lỗi từ API
            var errorMsg = await response.Content.ReadAsStringAsync();
            TempData["error"] = "Lỗi: " + errorMsg;

            return View(model);
        }




        // ======================================================
        // MY LEAVE REQUESTS - Nhân viên xem đơn nghỉ của chính mình
        // ======================================================
        public async Task<IActionResult> MyLeavesRequest()
        {
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;

            if (string.IsNullOrEmpty(empIdStr) || !Guid.TryParse(empIdStr, out Guid empId))
            {
                TempData["error"] = "Không thể xác định tài khoản nhân viên.";
                return RedirectToAction("Login", "Account");
            }

            var client = GetAuthorizedClient();

            List<LeaveDtos>? leaves;

            try
            {
                leaves = await client.GetFromJsonAsync<List<LeaveDtos>>($"api/leaves/by-emp/{empId}");
            }
            catch
            {
                leaves = new List<LeaveDtos>();
            }

            // Sort theo ngày gửi
            var result = leaves
                .OrderByDescending(l => l.RequestedAt)
                .ToList();

            return View(result);  // tạo View MyLeavesRequest.cshtml
        }

        // ======================================================
        // Xem chi tiết đơn nghỉ theo ID
        // ======================================================
        [HttpGet]
        public async Task<IActionResult> MyRequestDetail(int id)
        {
            var client = GetAuthorizedClient();

            LeaveDtos? leave;
            try
            {
                leave = await client.GetFromJsonAsync<LeaveDtos>($"api/leaves/{id}");
            }
            catch
            {
                leave = null;
            }

            if (leave == null)
            {
                TempData["error"] = "Không tìm thấy đơn nghỉ.";
                return RedirectToAction("Manager"); // hoặc Hr / MyLeavesRequest tùy context
            }

            return View(leave); // tạo view Details.cshtml để hiển thị chi tiết đơn nghỉ
        }
        // ======================================================
        // TIMEKEEPER: Xem lịch nghỉ đã duyệt theo phòng ban
        // Gọi API: api/leaves/approved/department/{deptId}
        // ======================================================
        [HttpGet]
        public async Task<IActionResult> Timekeeping(int? deptId)
        {
            var client = GetAuthorizedClient();

            // 1. Nếu chưa chọn phòng ban (lần đầu vào trang), lấy phòng ban của người đang login làm mặc định
            if (!deptId.HasValue)
            {
                var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
                if (!string.IsNullOrEmpty(empIdStr) && Guid.TryParse(empIdStr, out Guid empId))
                {
                    try
                    {
                        var employee = await client.GetFromJsonAsync<EmployeeDto>($"api/Employees/get-employee/{empId}");
                        if (employee != null)
                        {
                            deptId = employee.DeptId;
                        }
                    }
                    catch
                    {
                        // Không lấy được thông tin nhân viên thì thôi, để deptId = null
                    }
                }
            }

            List<LeaveViewModel>? leaves = new List<LeaveViewModel>();

            // 2. Nếu đã có deptId (từ param hoặc từ default user), gọi API lấy dữ liệu
            if (deptId.HasValue)
            {
                try
                {
                    var url = $"api/leaves/approved/department/{deptId}";
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        leaves = await response.Content.ReadFromJsonAsync<List<LeaveViewModel>>();
                        // Sắp xếp: Ngày nghỉ gần nhất lên đầu
                        leaves = leaves?.OrderByDescending(l => l.StartDate).ToList();
                        TempData["success"] = "Tải dữ liệu chấm công thành công!";
                    }
                    else
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        TempData["error"] = "Lỗi tải dữ liệu: " + content;
                    }
                }
                catch (Exception ex)
                {
                    TempData["error"] = "Lỗi kết nối API: " + ex.Message;
                }
            }
            else
            {
                TempData["info"] = "Vui lòng chọn phòng ban để xem dữ liệu.";
            }

            // 3. (Tùy chọn) Gọi API lấy danh sách tất cả phòng ban để hiển thị Dropdown trong View
            // Giả sử bạn có API: api/Departments
            try
            {
                var deptResponse = await client.GetAsync("api/Departments");
                if (deptResponse.IsSuccessStatusCode)
                {
                    // Bạn cần tạo class DepartmentDto hoặc dùng dynamic
                    var departments = await deptResponse.Content.ReadFromJsonAsync<List<dynamic>>();
                    ViewBag.Departments = departments;
                }
            }
            catch { /* Bỏ qua nếu chưa có API lấy list phòng ban */ }

            // Lưu deptId hiện tại vào ViewBag để View set selected cho Dropdown
            ViewBag.CurrentDeptId = deptId;

            return View(leaves ?? new List<LeaveViewModel>());
        }

    }
}
