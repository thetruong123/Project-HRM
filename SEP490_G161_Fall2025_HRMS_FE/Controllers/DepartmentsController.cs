using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http;
using System.Net.Http.Headers;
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

        // Hàm tạo HttpClient với JWT token
        // Tạo HttpClient với JWT token từ session
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

            var token = HttpContext.Session.GetString("JwtToken"); // Phải trùng với AuthController
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        // GET: /Departments
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            List<DepartmentViewModel> departments = new();
            List<DepartmentViewModel> parentDepartments = new();
            List<EmployeeViewModel> employees = new();

            try
            {
                // 1️⃣ Lấy danh sách phòng ban
                var deptResponse = await client.GetAsync("api/departments/list-department?choice=1");

                if (deptResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                    deptResponse.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Auth");

                if (deptResponse.IsSuccessStatusCode)
                {
                    var json = await deptResponse.Content.ReadAsStringAsync();
                    departments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                    parentDepartments = departments;

                    // 2️⃣ Lấy tên phòng ban cha
                    foreach (var dept in departments)
                    {
                        if (dept.ParentID.HasValue)
                        {
                            var parentResponse = await client.GetAsync($"api/departments/get-department/{dept.ParentID.Value}");
                            if (parentResponse.StatusCode == System.Net.HttpStatusCode.Forbidden)
                                dept.ParentName = "(Không có quyền xem)";
                            else if (parentResponse.IsSuccessStatusCode)
                            {
                                var parentJson = await parentResponse.Content.ReadAsStringAsync();
                                var parentDept = JsonSerializer.Deserialize<DepartmentViewModel>(parentJson,
                                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                                dept.ParentName = parentDept?.Name;
                            }
                        }
                    }
                }

                // 3️⃣ Lấy danh sách nhân viên
                var empResponse = await client.GetAsync("api/Employees/list-employee");
                if (empResponse.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Auth");
                else if (empResponse.IsSuccessStatusCode)
                {
                    var json = await empResponse.Content.ReadAsStringAsync();
                    employees = JsonSerializer.Deserialize<List<EmployeeViewModel>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }

                // 4️⃣ Lấy ảnh trưởng phòng cho từng phòng ban
                foreach (var dept in departments)
                {
                    if (dept.HeadEmpID.HasValue)
                    {
                        var empResponseById = await client.GetAsync($"api/employees/get-employee/{dept.HeadEmpID.Value}");
                        if (empResponseById.IsSuccessStatusCode)
                        {
                            var empJson = await empResponseById.Content.ReadAsStringAsync();
                            var emp = JsonSerializer.Deserialize<EmployeeViewModel>(empJson,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            if (emp != null)
                            {
                                dept.HeadName = emp.FullName;
                                dept.HeadPhotoUrl = emp.PhotoUrl; // <-- URL ảnh
                            }
                        }
                    }
                }
            }
            catch
            {
                ViewBag.Error = "Không thể tải dữ liệu từ server.";
            }

            ViewBag.ParentDepartments = parentDepartments;
            ViewBag.Employees = employees;
            return View(departments);
        }


        // POST: Add new department
        [HttpPost]
        public async Task<IActionResult> Add(string name, string? abbreviation, int? parentId)
        {
            try
            {
                var client = GetAuthorizedClient();

                var data = new Dictionary<string, string>
                {
                    { "name", name }
                };
                if (!string.IsNullOrEmpty(abbreviation))
                    data.Add("abbreviation", abbreviation);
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

        // POST: Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = GetAuthorizedClient();

                // Đổi từ DeleteAsync sang PutAsync
                var response = await client.PutAsync(
                    $"api/Departments/disable-department/{id}",
                    null // PUT không cần body
                );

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

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(int deptId, string name, string? abbreviation, int? parentId, Guid? headEmpId)
        {
            try
            {
                var client = GetAuthorizedClient();

                var data = new Dictionary<string, string>
        {
            { "deptId", deptId.ToString() },
            { "name", name }
        };
                if (!string.IsNullOrEmpty(abbreviation))
                    data.Add("abbreviation", abbreviation);
                if (parentId.HasValue)
                    data.Add("parentId", parentId.Value.ToString());
                if (headEmpId.HasValue)
                    data.Add("headEmpId", headEmpId.Value.ToString());   // ✅ chỉ cần key này

                var content = new FormUrlEncodedContent(data);
                var response = await client.PutAsync($"api/Departments/update-department/{deptId}", content);

                TempData[response.IsSuccessStatusCode ? "Success" : "Error"] =
                    response.IsSuccessStatusCode ? "Cập nhật phòng ban thành công!" : "Cập nhật thất bại. Vui lòng kiểm tra lại.";
            }
            catch
            {
                TempData["Error"] = "Lỗi kết nối đến server.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var client = GetAuthorizedClient();

            DepartmentViewModel? department = null;
            List<EmployeeDetailsDto> employees = new();

            try
            {
                // 1️⃣ Lấy thông tin phòng ban
                var deptResponse = await client.GetAsync($"api/departments/get-department/{id}");
                if (deptResponse.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Auth");

                if (!deptResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không tìm thấy phòng ban.";
                    return RedirectToAction("Index");
                }

                var deptJson = await deptResponse.Content.ReadAsStringAsync();
                department = JsonSerializer.Deserialize<DepartmentViewModel>(deptJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (department == null)
                {
                    TempData["Error"] = "Không tìm thấy phòng ban.";
                    return RedirectToAction("Index");
                }

                // 2️⃣ Lấy danh sách nhân viên (EmployeeDetailsDto)
                var empResponse = await client.GetAsync($"api/employees/get-employee-by-dep/{id}");

                if (empResponse.IsSuccessStatusCode)
                {
                    var empJson = await empResponse.Content.ReadAsStringAsync();
                    employees = JsonSerializer.Deserialize<List<EmployeeDetailsDto>>(empJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }

                // 3️⃣ Nếu có trưởng phòng → lấy info bằng EmployeeDetailsDto
                EmployeeDetailsDto? head = null;

                if (department.HeadEmpID.HasValue)
                {
                    var headResp = await client.GetAsync($"api/employees/get-employee/{department.HeadEmpID.Value}");
                    if (headResp.IsSuccessStatusCode)
                    {
                        var headJson = await headResp.Content.ReadAsStringAsync();
                        head = JsonSerializer.Deserialize<EmployeeDetailsDto>(headJson,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (head != null)
                        {
                            department.HeadName = head.FullName;
                            department.HeadPhotoUrl = head.PhotoUrl;
                        }
                    }
                }

                // 4️⃣ Gửi trưởng phòng xuống View (dễ render Org Chart)
                ViewBag.Head = head;
            }
            catch
            {
                TempData["Error"] = "Không thể tải dữ liệu từ server.";
                return RedirectToAction("Index");
            }

            ViewBag.Employees = employees;
            return View(department);
        }

       

    }
}
