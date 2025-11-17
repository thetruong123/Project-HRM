using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class EmployeesManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EmployeesManagerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Employees

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            List<DepartmentViewModel> allDepartments = new List<DepartmentViewModel>();
            List<EmployeeDto> employees = new List<EmployeeDto>();

            try
            {
                // 1. Lấy toàn bộ danh sách phòng ban
                var deptResponse = await client.GetAsync("api/departments/list-department?choice=0");
                if (deptResponse.StatusCode == System.Net.HttpStatusCode.Forbidden ||
    deptResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("AccessDenied", "Auth");
                }
                if (deptResponse.IsSuccessStatusCode)
                {
                    var deptJson = await deptResponse.Content.ReadAsStringAsync();
                    allDepartments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(deptJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<DepartmentViewModel>();

                    // Gán vào ViewBag để dropdown / filter
                    ViewBag.ParentDepartments = allDepartments;
                }

                // 2. Lấy danh sách nhân viên
                var empResponse = await client.GetAsync("api/Employees/list-employee");
                if (empResponse.IsSuccessStatusCode)
                {
                    var empJson = await empResponse.Content.ReadAsStringAsync();
                    employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<EmployeeDto>();
                }
                else
                {
                    ViewBag.Error = "Không thể tải danh sách nhân viên.";
                }

                // 3. Gán tên phòng ban cho từng nhân viên từ danh sách đã lấy
                foreach (var emp in employees)
                {
                    if (emp.DeptId != 0)
                    {
                        var dept = allDepartments.FirstOrDefault(d => d.DeptID == emp.DeptId);
                        emp.DepartmentName = dept?.Name ?? "Không có";
                    }
                    else
                    {
                        emp.DepartmentName = "Không có";
                    }
                }
            }
            catch
            {
                ViewBag.Error = "Không thể tải dữ liệu từ server.";
            }

            return View(employees);
        }
        [HttpGet]
        public IActionResult AddEmployees()
        {
            // 🔹 Xóa các thông báo cũ (nếu có)
            TempData.Remove("Message");
            TempData.Remove("Success");

            var model = new EmployeeCreateDto
            {
                Dob = DateOnly.FromDateTime(DateTime.Today),
                HireDate = DateOnly.FromDateTime(DateTime.Today)
            };
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEmployees(EmployeeCreateDto emp)
        {


            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Converters = { new DateOnlyJsonConverter() }
                };

                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(emp, options),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("api/Employees/add-new-employee", jsonContent);
                var message = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Thêm nhân viên thành công!";
                    TempData["Success"] = true;
                    return RedirectToAction("Index");
                }

                TempData["Message"] = message;
                return View(emp);
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Lỗi: " + ex.Message;
                return View(emp);
            }
        }

        public async Task<IActionResult> Details(Guid empId)
        {
            var emp = await GetApiDataAsync<EmployeeDetailsDto>($"api/Employees/get-employee/{empId}");
            if(emp == null)
            {
                return RedirectToAction("AccessDenied", "Auth");
            }
            return View(emp);
        }
        private async Task<T> GetApiDataAsync<T>(string relativePath)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri("https://localhost:7193/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                using var response = await client.GetAsync(relativePath);
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden ||
        response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
        response.StatusCode == HttpStatusCode.NotFound)
                {
                    return default;
                }
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return System.Text.Json.JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return default;
            }
        }

        // Converter cho DateOnly
        public class DateOnlyJsonConverter : JsonConverter<DateOnly>
        {
            private readonly string format = "yyyy-MM-dd";
            public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                => DateOnly.Parse(reader.GetString()!);
            public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
                => writer.WriteStringValue(value.ToString(format));
        }
    }
}



