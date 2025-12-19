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
        private readonly IConfiguration _configuration;
        public DepartmentsController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        // Hàm tạo HttpClient với JWT token
        // Tạo HttpClient với JWT token từ session
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:InternalUrl"] ?? _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            var token = HttpContext.Session.GetString("JwtToken"); // Phải trùng với AuthController
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK, không lỗi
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

                var redirect = CheckAuth(deptResponse);
                if (redirect != null) return redirect;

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
                            redirect = CheckAuth(parentResponse);
                            if (redirect != null) return redirect;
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
                redirect = CheckAuth(empResponse);
                if (redirect != null) return redirect;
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
                        redirect = CheckAuth(empResponseById);
                        if (redirect != null) return redirect;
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
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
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
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;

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
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;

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
                    var redirect = CheckAuth(deptResponse);
                    if (redirect != null) return redirect;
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

        [HttpPost]
        public async Task<IActionResult> AppointHead(int deptId, Guid newHeadId)
        {
            try
            {
                var client = GetAuthorizedClient();

                // Tạo payload JSON gửi lên API
                var payload = new { newHeadId = newHeadId };
                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                // Gọi API PUT: api/Department/{id}/appoint-head
                var response = await client.PutAsync($"api/Department/{deptId}/appoint-head", jsonContent);
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Bổ nhiệm trưởng phòng thành công!";
                }
                else
                {
                    // Đọc lỗi từ API trả về (nếu có)
                    var errorContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var errObj = JsonDocument.Parse(errorContent);
                        var errMsg = errObj.RootElement.GetProperty("message").GetString();
                        TempData["Error"] = errMsg;
                    }
                    catch
                    {
                        TempData["Error"] = "Bổ nhiệm thất bại. Vui lòng thử lại.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi kết nối: " + ex.Message;
            }

            // Quay lại trang chi tiết của phòng ban đó
            return RedirectToAction("Detail", new { id = deptId });
        }

        [HttpGet]
        public async Task<IActionResult> MyDepartment()
        {
            // 1. Lấy Client có kèm Token (để xác thực)
            var client = GetAuthorizedClient();

            // Model chứa danh sách nhân viên trả về cho View
            List<EmployeeDetailsDto> teamMembers = new();
            DepartmentViewModel? myDept = null;

            try
            {
                // 2. Lấy EmpId từ Session (được lưu lúc Login)
                var currentEmpIdStr = User.FindFirst("EmpId")?.Value;
                if (string.IsNullOrEmpty(currentEmpIdStr))
                {
                    return RedirectToAction("Login", "Auth"); // Chưa đăng nhập -> đá về Login
                }

                // 3. Lấy thông tin cá nhân của người đang đăng nhập (để tìm DeptId)
                // Giả sử bạn có API lấy chi tiết 1 nhân viên: api/employees/get-employee/{id}
                var meResponse = await client.GetAsync($"api/employees/get-employee/{currentEmpIdStr}");
                var redirect = CheckAuth(meResponse);
                if (redirect != null) return redirect;
                
                if (!meResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể lấy thông tin cá nhân.";
                    return RedirectToAction("Index", "Home");
                }

                var meJson = await meResponse.Content.ReadAsStringAsync();
                var me = JsonSerializer.Deserialize<EmployeeDetailsDto>(meJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // Kiểm tra xem nhân viên có thuộc phòng nào không
                if (me == null || me.DeptId == null || me.DeptId == 0)
                {
                    ViewBag.Error = "Bạn chưa được phân công vào phòng ban nào.";
                    return View(new List<EmployeeDetailsDto>());
                }

                // 4. Lấy thông tin chi tiết Phòng ban (để hiển thị Tên phòng lên tiêu đề)
                var deptResponse = await client.GetAsync($"api/departments/get-department/{me.DeptId}");
                redirect = CheckAuth(deptResponse);
                if (redirect != null) return redirect;
                if (deptResponse.IsSuccessStatusCode)
                {
                    var deptJson = await deptResponse.Content.ReadAsStringAsync();
                    myDept = JsonSerializer.Deserialize<DepartmentViewModel>(deptJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                // 5. GỌI API CỦA BẠN: Lấy danh sách nhân viên theo DeptId
                // Route này khớp với [HttpGet("get-employee-by-dep/{id}")]
                var teamResponse = await client.GetAsync($"api/employees/get-employee-by-dep/{me.DeptId}");
                redirect = CheckAuth(teamResponse);
                if (redirect != null) return redirect;
                if (teamResponse.IsSuccessStatusCode)
                {
                    var teamJson = await teamResponse.Content.ReadAsStringAsync();
                    teamMembers = JsonSerializer.Deserialize<List<EmployeeDetailsDto>>(teamJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }

                // Gửi dữ liệu sang View
                ViewBag.MyDept = myDept;
                ViewBag.CurrentEmpId = Guid.Parse(currentEmpIdStr); // Để highlight bản thân trong danh sách
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi kết nối: " + ex.Message;
            }

            return View(teamMembers);
        }
    }
}
