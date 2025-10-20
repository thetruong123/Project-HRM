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
            client.BaseAddress = new Uri("https://localhost:7193/");

            List<DepartmentViewModel> departments = new List<DepartmentViewModel>();
            List<DepartmentViewModel> parentDepartments = new List<DepartmentViewModel>();

            try
            {
                // Lấy tất cả phòng ban
                var response = await client.GetAsync("api/Departments/list-department");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    departments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<DepartmentViewModel>();

                    // Gán parent departments (có thể lọc nếu muốn)
                    parentDepartments = departments;
                }
            }
            catch
            {
                ViewBag.Error = "Không thể tải dữ liệu phòng ban";
            }

            ViewBag.ParentDepartments = parentDepartments;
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
    }
}
