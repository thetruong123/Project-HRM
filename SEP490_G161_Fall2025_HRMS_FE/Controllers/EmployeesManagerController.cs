using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class EmployeesManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public EmployeesManagerController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK, không lỗi
        }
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

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        // GET: /Employees
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();
            List<DepartmentViewModel> allDepartments = new();
            List<EmployeeDto> employees = new();

            try
            {
                var deptResponse = await client.GetAsync("api/departments/list-department?choice=1");
                var redirect = CheckAuth(deptResponse);
                if (redirect != null) return redirect;
                

                if (deptResponse.IsSuccessStatusCode)
                {
                    var deptJson = await deptResponse.Content.ReadAsStringAsync();
                    allDepartments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(deptJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentViewModel>();

                    ViewBag.ParentDepartments = allDepartments;
                }

                var empResponse = await client.GetAsync("api/Employees/list-employee");
                if (empResponse.IsSuccessStatusCode)
                {
                    var empJson = await empResponse.Content.ReadAsStringAsync();
                    employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeDto>();
                }

                // Gán tên phòng ban
                foreach (var emp in employees)
                {
                    emp.DepartmentName = emp.DeptId != 0
                        ? allDepartments.FirstOrDefault(d => d.DeptID == emp.DeptId)?.Name ?? "Không có"
                        : "Không có";
                }
            }
            catch
            {
                ViewBag.Error = "Không thể tải dữ liệu từ server.";
            }

            return View(employees);
        }

        [HttpGet]
        public async Task<IActionResult> InactiveEmployee()
        {
            var client = GetAuthorizedClient();
            List<DepartmentViewModel> allDepartments = new();
            List<EmployeeDto> employees = new();

            try
            {
                var deptResponse = await client.GetAsync("api/departments/list-department?choice=1");
                if (deptResponse.StatusCode == System.Net.HttpStatusCode.Forbidden ||
                    deptResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    return RedirectToAction("AccessDenied", "Auth");

                if (deptResponse.IsSuccessStatusCode)
                {
                    var deptJson = await deptResponse.Content.ReadAsStringAsync();
                    allDepartments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(deptJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentViewModel>();

                    ViewBag.ParentDepartments = allDepartments;
                }

                var empResponse = await client.GetAsync("api/Employees/inactive-employee");
                var redirect = CheckAuth(empResponse);
                if (redirect != null) return redirect;
                if (empResponse.IsSuccessStatusCode)
                {
                    var empJson = await empResponse.Content.ReadAsStringAsync();
                    employees = JsonSerializer.Deserialize<List<EmployeeDto>>(empJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeDto>();
                }

                // Gán tên phòng ban
                foreach (var emp in employees)
                {
                    emp.DepartmentName = emp.DeptId != 0
                        ? allDepartments.FirstOrDefault(d => d.DeptID == emp.DeptId)?.Name ?? "Không có"
                        : "Không có";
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
                var client = GetAuthorizedClient();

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
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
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

        [HttpGet]
        public async Task<IActionResult> EditEmployees(Guid id)
        {
            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"api/Employees/get-employee/{id}");
            var redirect = CheckAuth(response);
            if (redirect != null) return redirect; ;

            var empJson = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new DateOnlyJsonConverter() }
            };
            var apiEmp = JsonSerializer.Deserialize<EmployeeDto>(empJson, options);
            if (apiEmp == null) return RedirectToAction("Index");

            // Map sang form DTO
            var empForm = new EmployeeUpdateDto
            {
                Id = apiEmp.EmpId,
                FirstName = apiEmp.FirstName,
                LastName = apiEmp.LastName,
                Dob = apiEmp.Dob.ToDateTime(TimeOnly.MinValue),
                HireDate = apiEmp.HireDate.ToDateTime(TimeOnly.MinValue),
                Gender = apiEmp.Gender,
                PhoneNumber = apiEmp.PhoneNumber,
                Address = apiEmp.Address,
                DeptId = apiEmp.DeptId,
                NativePlace = apiEmp.NativePlace,
                Ethnicity = apiEmp.Ethnicity,
                EducationLevel = apiEmp.EducationLevel,
                HealthStatus = apiEmp.HealthStatus,
                Religion = apiEmp.Religion,
                Major = apiEmp.Major,
                TrainingType = apiEmp.TrainingType
            };

            return View(empForm);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployees(Guid id, EmployeeUpdateDto empDto)
        {
            var client = GetAuthorizedClient();

            // Chuyển từ DateTime -> DateOnly
            var updateEmp = new
            {
                empId = empDto.Id,
                firstName = empDto.FirstName,
                lastName = empDto.LastName,
                dob = DateOnly.FromDateTime(empDto.Dob),
                hireDate = DateOnly.FromDateTime(empDto.HireDate),
                gender = empDto.Gender,
                phoneNumber = empDto.PhoneNumber,
                address = empDto.Address,
                deptId = empDto.DeptId,

                // 🔥 Thêm 7 trường mới
                nativePlace = empDto.NativePlace,
                ethnicity = empDto.Ethnicity,
                religion = empDto.Religion,
                educationLevel = empDto.EducationLevel,
                major = empDto.Major,
                trainingType = empDto.TrainingType,
                healthStatus = empDto.HealthStatus
            };


            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new DateOnlyJsonConverter() } // converter DateOnly
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(updateEmp, options),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PutAsync($"api/Employees/update-employee/{id}", jsonContent);
            var redirect = CheckAuth(response);
            if (redirect != null) return redirect;
            var message = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Cập nhật nhân viên thành công!";
                TempData["Success"] = true;
                return RedirectToAction("Index");
            }

            TempData["Message"] = message;
            return View(empDto);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid empId)
        {
            var client = GetAuthorizedClient();

            // 1. Lấy nhân viên
            var empResponse = await client.GetAsync($"api/Employees/get-employee/{empId}");
            var redirect = CheckAuth(empResponse);
            if (redirect != null) return redirect;

            var empJson = await empResponse.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new DateOnlyJsonConverter() }
            };
            var apiEmp = JsonSerializer.Deserialize<EmployeeDto>(empJson, options);
            if (apiEmp == null)
            {
                TempData["Message"] = "Lỗi khi tải thông tin nhân viên!";
                return RedirectToAction("Index");
            }

            // 2. Lấy danh sách phòng ban
            var deptResponse = await client.GetAsync("api/departments/list-department?choice=1");
           redirect = CheckAuth(deptResponse);
            if (redirect != null) return redirect;
            List<DepartmentViewModel> allDepartments = new();
            if (deptResponse.IsSuccessStatusCode)
            {
                var deptJson = await deptResponse.Content.ReadAsStringAsync();
                allDepartments = JsonSerializer.Deserialize<List<DepartmentViewModel>>(deptJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<DepartmentViewModel>();
            }

            // 3. Map sang DTO hiển thị chi tiết
            var empDetail = new EmployeedetailDto
            {
                EmpId = apiEmp.EmpId,
                EmpNo = apiEmp.EmpNo,
                FirstName = apiEmp.FirstName,
                LastName = apiEmp.LastName,
                Dob = apiEmp.Dob,
                Gender = apiEmp.Gender,
                PhoneNumber = apiEmp.PhoneNumber,
                Address = apiEmp.Address,
                PhotoUrl = apiEmp.PhotoUrl,
                Status = apiEmp.Status,
                Deptname = apiEmp.DeptId != null
                            ? allDepartments.FirstOrDefault(d => d.DeptID == apiEmp.DeptId)?.Name ?? "Chưa có"
                            : "Chưa có",
                Position = apiEmp.Position,
                Certifications = apiEmp.Certifications,
                NativePlace = apiEmp.NativePlace,
                Ethnicity = apiEmp.Ethnicity,
                EducationLevel = apiEmp.EducationLevel,
                HealthStatus = apiEmp.HealthStatus,
                Religion = apiEmp.Religion,
                Major = apiEmp.Major,
                Email = apiEmp.Email,
                TrainingType = apiEmp.TrainingType
               
            };

            ViewBag.AllDepartments = allDepartments;

            return View(empDetail);
        }

        [HttpPost]

        public async Task<IActionResult> AssignDepartment(Guid empId, int deptId)
        {
            try
            {
                var client = GetAuthorizedClient();

                var data = new Dictionary<string, string>
        {
            { "empId", empId.ToString() },
            { "deptId", deptId.ToString() }
        };

                var content = new FormUrlEncodedContent(data);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

                var response = await client.PostAsync("api/Departments/add-employee-to-department", content);
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                var message = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Gán phòng ban thành công!";
                    TempData["Success"] = true;
                }
                else
                {
                    TempData["Message"] = "Lỗi: " + message;
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Index");

        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var client = GetAuthorizedClient();

            try
            {
                var response = await client.PostAsync($"api/Employees/disable-employee/{id}", null);
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                var message = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Vô hiệu hóa nhân viên thành công!";
                    TempData["Success"] = true;
                }
                else
                {
                    TempData["Message"] = "Lỗi: " + message;
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
      
        public async Task<IActionResult> TransferDepartment(Guid empId, int newDeptId)
        {
            var client = GetAuthorizedClient(); // HttpClient có JWT

            try
            {
                var data = new Dictionary<string, string>
{
    { "empId", empId.ToString() },
    { "depId", newDeptId.ToString() }
};

                var content = new FormUrlEncodedContent(data);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");


                // Gọi API PUT
                var response = await client.PutAsync("api/departments/transfer-employee-to-department", content);
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                var message = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = $"Điều chuyển nhân viên #{empId} sang phòng ban #{newDeptId} thành công!";
                }
                else
                {
                    var msg = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"Điều chuyển thất bại: {msg}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Điều chuyển thất bại: {ex.Message}";
            }

            return RedirectToAction("Detail", "EmployeesManager", new { empId = empId });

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
