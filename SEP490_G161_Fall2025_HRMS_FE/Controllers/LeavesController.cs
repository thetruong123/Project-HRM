using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using SEP490_G161_Fall2025_HRMS_FE.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class LeavesController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _configuration;
        public LeavesController(IHttpClientFactory httpFactory, IConfiguration configuration)
        {
            _httpFactory = httpFactory;
            _configuration = configuration;
        }

        private HttpClient GetClient()
        {
            var client = _httpFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        // ----------------------------- AUTH CHECK -----------------------------
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null;
        }

        // ----------------------------- Helper: Get DeptId -----------------------------
        private async Task<int?> GetDeptId(Guid empId, HttpClient client)
        {
            var resp = await client.GetAsync($"api/Employees/get-employee/{empId}");

            var redirect = CheckAuth(resp);
            if (redirect != null) return null;

            if (!resp.IsSuccessStatusCode) return null;

            var emp = await resp.Content.ReadFromJsonAsync<EmployeeDto>();
            return emp?.DeptId;
        }

        // ----------------------------- MANAGER: xem đơn <= 3 ngày -----------------------------
        [HttpGet]
        public async Task<IActionResult> Manager()
        {
            // Lấy Employee ID từ Claim
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (!Guid.TryParse(empIdStr, out Guid empId))
                return RedirectToAction("Login", "Auth");

            var client = GetClient();

            // Lấy phòng ban của user
            var deptId = await GetDeptId(empId, client);
            if (deptId == null)
            {
                TempData["error"] = "Không lấy được thông tin phòng ban!";
                return RedirectToAction("Index", "Home");
            }

            var url = $"api/leaves/by-dept-for-manager?deptId={deptId}&empId={empId}";
            var resp = await client.GetAsync(url);

            var redirect = CheckAuth(resp);
            if (redirect != null) return redirect;

            List<LeaveViewModel> leaves = new();

            if (resp.IsSuccessStatusCode)
            {
                leaves = await resp.Content.ReadFromJsonAsync<List<LeaveViewModel>>() ?? new();
            }
            else
            {
                TempData["error"] = await resp.Content.ReadAsStringAsync();
            }

            return View(leaves.OrderByDescending(x => x.StartDate));
        }

        // ----------------------------- PARENT DEPARTMENT -----------------------------
        [HttpGet]
        public async Task<IActionResult> ParentDepartment()
        {
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (!Guid.TryParse(empIdStr, out Guid empId))
                return RedirectToAction("Login", "Auth");

            var client = GetClient();

            var deptId = await GetDeptId(empId, client);
            if (deptId == null)
            {
                TempData["error"] = "Không lấy được thông tin phòng ban!";
                return RedirectToAction("Index", "Home");
            }

            var resp = await client.GetAsync($"api/leaves/child-head-leaves/{deptId}");

            var redirect = CheckAuth(resp);
            if (redirect != null) return redirect;

            List<LeaveViewModel> leaves = new();

            if (resp.IsSuccessStatusCode)
            {
                leaves = await resp.Content.ReadFromJsonAsync<List<LeaveViewModel>>() ?? new();
            }
            else
            {
                TempData["error"] = await resp.Content.ReadAsStringAsync();
            }

            return View(leaves.OrderByDescending(x => x.StartDate));
        }

        // ----------------------------- HR -----------------------------
        public IActionResult Hr()
        {
            return View();
        }

        // ----------------------------- FORM SEND REQUEST -----------------------------
        [HttpGet]
        public IActionResult SendRequest() => View();

        // SUBMIT yêu cầu nghỉ
        [HttpPost]
        public async Task<IActionResult> SendRequest(CreateLeaveDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;

            if (!Guid.TryParse(empIdStr, out Guid empId))
                return RedirectToAction("Login", "Auth");

            model.EmpId = empId;

            var client = GetClient();
            var resp = await client.PostAsJsonAsync("api/Leaves/create", model);

            var redirect = CheckAuth(resp);
            if (redirect != null) return redirect;

            if (resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadFromJsonAsync<ApiMessage>();
                TempData["success"] = msg?.message ?? "Gửi thành công";
                return RedirectToAction("SendRequest");
            }

            TempData["error"] = await resp.Content.ReadAsStringAsync();
            return View(model);
        }

        // ----------------------------- My Requests -----------------------------
        public async Task<IActionResult> MyLeavesRequest()
        {
            var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;

            if (!Guid.TryParse(empIdStr, out Guid empId))
                return RedirectToAction("Login", "Auth");

            var client = GetClient();
            var resp = await client.GetAsync($"api/leaves/by-emp/{empId}");

            var redirect = CheckAuth(resp);
            if (redirect != null) return redirect;

            List<LeaveDtos> leaves = new();

            if (resp.IsSuccessStatusCode)
                leaves = await resp.Content.ReadFromJsonAsync<List<LeaveDtos>>() ?? new();

            return View(leaves.OrderByDescending(x => x.RequestedAt));
        }

        // ----------------------------- Detail -----------------------------
        [HttpGet]
        public async Task<IActionResult> MyRequestDetail(int id)
        {
            var client = GetClient();
            var resp = await client.GetAsync($"api/leaves/{id}");

            var redirect = CheckAuth(resp);
            if (redirect != null) return redirect;

            if (!resp.IsSuccessStatusCode)
                return RedirectToAction("Manager");

            var data = await resp.Content.ReadFromJsonAsync<LeaveDtos>();
            return View(data);
        }

        // ----------------------------- TIMEKEEPING -----------------------------
        [HttpGet]
        public async Task<IActionResult> Timekeeping(int? deptId)
        {
            var client = GetClient();

            // Nếu chưa chọn deptId -> lấy deptId user
            if (!deptId.HasValue)
            {
                var empIdStr = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
                if (Guid.TryParse(empIdStr, out Guid empId))
                    deptId = await GetDeptId(empId, client);
            }

            List<LeaveViewModel> leaves = new();

            if (deptId.HasValue)
            {
                var resp = await client.GetAsync($"api/leaves/approved/department/{deptId}");

                var redirect = CheckAuth(resp);
                if (redirect != null) return redirect;

                if (resp.IsSuccessStatusCode)
                    leaves = await resp.Content.ReadFromJsonAsync<List<LeaveViewModel>>() ?? new();
                else
                    TempData["error"] = await resp.Content.ReadAsStringAsync();
            }

            // Lấy list phòng ban (nếu API có)
            try
            {
                var resp = await client.GetAsync("api/Departments");
                if (resp.IsSuccessStatusCode)
                    ViewBag.Departments = await resp.Content.ReadFromJsonAsync<List<dynamic>>();
            }
            catch { }

            ViewBag.CurrentDeptId = deptId;
            return View(leaves.OrderByDescending(x => x.StartDate));
        }
    }
}
