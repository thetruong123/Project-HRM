using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DepartmentsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Departments
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            if (client.BaseAddress == null)
            {
                
                client.BaseAddress = new Uri("https://localhost:7193/");
            }
            List<DepartmentViewModel> departments = new List<DepartmentViewModel>();
            List<DepartmentViewModel> parentDepartments = new List<DepartmentViewModel>();
            List<EmployeeViewModel> employees = new List<EmployeeViewModel>();

            try
            {
                // Lấy danh sách phòng ban
                var deptResponse = await client.GetAsync("api/departments/list-department?choice=0");
                if (deptResponse.IsSuccessStatusCode)
                {
                    var json = await deptResponse.Content.ReadAsStringAsync();
                    departments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentViewModel>();
                    parentDepartments = departments;
                }

                // Lấy danh sách nhân viên từ API Employees
                var empResponse = await client.GetAsync("api/Employees/list-employee");
                if (empResponse.IsSuccessStatusCode)
                {
                    var json = await empResponse.Content.ReadAsStringAsync();
                    employees = JsonSerializer.Deserialize<List<EmployeeViewModel>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeViewModel>();
                }
            }
            catch
            {
                ViewBag.Error = "Không thể tải dữ liệu từ server.";
            }

            ViewBag.ParentDepartments = parentDepartments;
            ViewBag.Employees = employees; // bắt buộc gán để dropdown không null
            return View(departments);
        }



        // POST: /Departments/Add
        [HttpPost]
        public async Task<IActionResult> Add(string name, int? parentId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");

                var data = new Dictionary<string, string>
                {
                    { "name", name }
                };
                if (parentId.HasValue)
                    data.Add("parentId", parentId.Value.ToString());

                var content = new FormUrlEncodedContent(data);
                var response = await client.PostAsync("api/departments/add-new-department", content);

                if (response.IsSuccessStatusCode)
                    TempData["Success"] = "Thêm phòng ban thành công!";
                else
                    TempData["Error"] = "Thêm thất bại.";
            }
            catch
            {
                TempData["Error"] = "Lỗi kết nối tới server.";
            }

            return RedirectToAction("Index");
        }

        // POST: /Departments/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");

                var response = await client.DeleteAsync($"api/departments/{id}");

                if (response.IsSuccessStatusCode)
                    TempData["Success"] = "Xóa phòng ban thành công!";
                else
                    TempData["Error"] = "Không thể xóa phòng ban.";
            }
            catch
            {
                TempData["Error"] = "Lỗi kết nối tới server.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int deptId, string name, int? parentId, int? managerId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");

                // Tạo dữ liệu để gửi lên API (có thể dùng JSON hoặc FormData)
                var data = new
                {
                    DepartmentId = deptId,
                    Name = name,
                    ParentId = parentId,
                    ManagerId = managerId
                };

                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Gọi API update
                var response = await client.PutAsync($"api/Departments/update-department/{deptId}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Cập nhật phòng ban thành công!";
                }
                else
                {
                    TempData["Error"] = "Cập nhật thất bại. Vui lòng kiểm tra lại.";
                }
            }
            catch
            {
                TempData["Error"] = "Lỗi kết nối đến server.";
            }

            return RedirectToAction("Index");
        }

    }
}
