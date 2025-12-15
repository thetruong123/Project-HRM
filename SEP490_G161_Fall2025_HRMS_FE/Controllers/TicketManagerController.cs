using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class TicketManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public TicketManagerController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient("AuthorizedClient");
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            // 1. Lấy EmpId của user đang login
            var empIdString = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdString) || !Guid.TryParse(empIdString, out Guid empId))
            {
                ViewBag.Error = "Không tìm thấy EmpId trong session.";
                return View(new List<HelpDeskTicketProgessDto>());
            }

            // 2. Gọi API lấy thông tin chi tiết nhân viên để lấy DeptId
            var empResp = await client.GetAsync($"api/Employees/get-employee/{empId}");
            if (!empResp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Không thể lấy thông tin nhân viên.";
                return View(new List<HelpDeskTicketProgessDto>());
            }

            var empJson = await empResp.Content.ReadAsStringAsync();
            var empData = JsonSerializer.Deserialize<EmployeeDto>(empJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (empData == null)
            {
                ViewBag.Error = "Không đọc được thông tin nhân viên.";
                return View(new List<HelpDeskTicketProgessDto>());
            }

            int deptId = empData.DeptId ?? 0;

            if (deptId == 0)
            {
                ViewBag.Error = "Nhân viên không thuộc phòng ban nào.";
                return View(new List<HelpDeskTicketProgessDto>());
            }


            // 3. Gọi API lấy danh sách nhân viên phòng đó
            var empListResp = await client.GetAsync($"api/Employees/get-employee-by-dep/{deptId}");
            var empListJson = await empListResp.Content.ReadAsStringAsync();

            var deptEmployees = JsonSerializer.Deserialize<List<EmployeeDto>>(empListJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.DeptEmployees = deptEmployees; // Dùng để hiển thị combobox

            // 4. Load danh sách ticket như cũ
            // 4. Load danh sách ticket
            var response = await client.GetAsync("api/HelpDesk/progress/all");
            var json = await response.Content.ReadAsStringAsync();

            // Check Unauthorized / Forbidden
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Items["API_AUTH_ERROR"] = "UNAUTHORIZED";
                return new EmptyResult();
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                HttpContext.Items["API_AUTH_ERROR"] = "FORBIDDEN";
                return new EmptyResult();
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "API lỗi: " + json;
                return View(new List<HelpDeskTicketProgessDto>());
            }

            // =============== FIX JSON LỖI TẠI ĐÂY =====================
            List<HelpDeskTicketProgessDto> list = new();

            try
            {
                var trimmed = json.Trim();

                // TH1: API trả list []
                if (trimmed.StartsWith("["))
                {
                    list = JsonSerializer.Deserialize<List<HelpDeskTicketProgessDto>>(
                        trimmed,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );
                }
                else if (trimmed.StartsWith("{"))
                {
                    // Thử parse object → lấy data nếu có
                    var doc = JsonDocument.Parse(trimmed);

                    if (doc.RootElement.TryGetProperty("data", out var dataElement)
                        && dataElement.ValueKind == JsonValueKind.Array)
                    {
                        list = JsonSerializer.Deserialize<List<HelpDeskTicketProgessDto>>(
                            dataElement.GetRawText(),
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );
                    }
                    else
                    {
                        ViewBag.Error = "API không trả danh sách ticket hợp lệ.";
                        return View(new List<HelpDeskTicketProgessDto>());
                    }
                }
                else
                {
                    ViewBag.Error = "API trả về dữ liệu không phải JSON.";
                    return View(new List<HelpDeskTicketProgessDto>());
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi đọc JSON API: " + ex.Message + " | JSON: " + json;
                return View(new List<HelpDeskTicketProgessDto>());
            }
            // =============== END FIX =====================

            return View(list ?? new List<HelpDeskTicketProgessDto>());


        }

        [HttpGet]
        public async Task<IActionResult> ProcessTicket()
        {
            var client = GetAuthorizedClient();

            // Lấy EmpId của user đang login
            var empIdString = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (string.IsNullOrEmpty(empIdString) || !Guid.TryParse(empIdString, out Guid empId))
            {
                ViewBag.Error = "Không tìm thấy EmpId trong session.";
                return View(new List<HelpDeskTicketProgessDto>());
            }

            // Gọi API
            var response = await client.GetAsync($"api/HelpDesk/my-process-ticket/{empId}");
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Items["API_AUTH_ERROR"] = "UNAUTHORIZED";
                return new EmptyResult();
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                HttpContext.Items["API_AUTH_ERROR"] = "FORBIDDEN";
                return new EmptyResult();
            }
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                return View(new List<HelpDeskTicketProgessDto>());
            }

            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(json))
            {
                ViewBag.Error = "API trả về dữ liệu rỗng.";
                return View(new List<HelpDeskTicketProgessDto>());
            }

            // Deserialize trực tiếp vì JSON là array
            var list = JsonSerializer.Deserialize<List<HelpDeskTicketProgessDto>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            return View(list ?? new List<HelpDeskTicketProgessDto>());
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int ticketId)
        {
            var client = GetAuthorizedClient();

            var response = await client.GetAsync($"api/HelpDesk/detail/{ticketId}");
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Items["API_AUTH_ERROR"] = "UNAUTHORIZED";
                return new EmptyResult();
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                HttpContext.Items["API_AUTH_ERROR"] = "FORBIDDEN";
                return new EmptyResult();
            }
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API trả về lỗi: {response.StatusCode}";
                return View(null);
            }

            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(json))
            {
                ViewBag.Error = "API trả về dữ liệu rỗng.";
                return View(null);
            }

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var ticketJson = root.GetProperty("ticket").GetRawText();
            var logsJson = root.GetProperty("logs").GetRawText();

            var ticket = JsonSerializer.Deserialize<HelpDeskTicketProgessDto>(ticketJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var logs = JsonSerializer.Deserialize<List<HelpDeskLogDto>>(logsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.Logs = logs;
            return View(ticket);
        }



    }
}
