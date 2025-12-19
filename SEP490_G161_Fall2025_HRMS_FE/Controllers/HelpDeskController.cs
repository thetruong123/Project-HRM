using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class HelpDeskController : Controller
    {
        private readonly HttpClient _http;
        private readonly ILogger<HelpDeskController> _logger;
        // Xóa dòng _apiBase vì ta sẽ dùng BaseAddress + đường dẫn tương đối

        // 1. Thêm IConfiguration vào Constructor
        public HelpDeskController(IHttpClientFactory clientFactory, ILogger<HelpDeskController> logger, IConfiguration configuration)
        {
            _http = clientFactory.CreateClient();
            _logger = logger;

            // 2. Đọc BaseUrl từ file config (để Docker có thể đổi được)
            var baseUrl = configuration["ApiSettings:InternalUrl"] ?? configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            _http.BaseAddress = new Uri(baseUrl);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null;
        }

        private void AttachJwt()
        {
            var token = User.Claims.FirstOrDefault(c => c.Type == "JwtToken")?.Value;
            _http.DefaultRequestHeaders.Authorization = null;
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            AttachJwt();

            var empIdClaim = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            if (!Guid.TryParse(empIdClaim, out Guid empId) || empId == Guid.Empty)
            {
                TempData["Error"] = "Không tìm thấy thông tin nhân viên. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // 3. Sửa đường dẫn thành tương đối (bỏ _apiBase)
                // Docker sẽ tự điền BaseUrl vào trước "api/helpdesk..."
                var res = await _http.GetAsync($"api/helpdesk/mytickets/{empId}");

                var redirect = CheckAuth(res);
                if (redirect != null) return redirect;

                if (!res.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải danh sách yêu cầu hỗ trợ.";
                    return View(new List<HelpDeskTicketVM>());
                }

                var json = await res.Content.ReadAsStringAsync();
                var tickets = JsonSerializer.Deserialize<List<HelpDeskTicketVM>>(json,
                              new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<HelpDeskTicketVM>();

                return View(tickets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gọi API helpdesk");
                TempData["Error"] = "Không thể tải danh sách yêu cầu hỗ trợ.";
                return View(new List<HelpDeskTicketVM>());
            }
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HelpDeskTicketVM ticket)
        {
            AttachJwt();

            var empIdClaim = User.Claims.FirstOrDefault(c => c.Type == "EmpId")?.Value;
            Guid.TryParse(empIdClaim, out Guid empId);

            var form = new MultipartFormDataContent
            {
                { new StringContent(empId.ToString()), "EmpId" },
                { new StringContent(ticket.Title ?? ""), "Title" },
                { new StringContent(ticket.Description ?? ""), "Description" },
                { new StringContent("Pending"), "Status" },
                { new StringContent(ticket.Priority.ToString()), "Priority" }
            };

            if (ticket.File != null)
            {
                var stream = ticket.File.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(ticket.File.ContentType);
                form.Add(fileContent, "File", ticket.File.FileName);
            }

            // 4. Sửa đường dẫn thành tương đối
            var res = await _http.PostAsync($"api/helpdesk/create", form);

            var redirect = CheckAuth(res);
            if (redirect != null) return redirect;

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể tạo yêu cầu hỗ trợ.";
                return View(ticket);
            }

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            AttachJwt();

            if (id <= 0)
            {
                TempData["Error"] = "ID yêu cầu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // 5. Sửa đường dẫn thành tương đối
                var res = await _http.GetAsync($"api/helpdesk/detail/{id}");

                var redirect = CheckAuth(res);
                if (redirect != null) return redirect;

                if (!res.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không tìm thấy yêu cầu hỗ trợ này.";
                    return RedirectToAction(nameof(Index));
                }

                var json = await res.Content.ReadAsStringAsync();
                var detail = JsonSerializer.Deserialize<HelpDeskTicketDetailVM>(json,
                              new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (detail == null)
                {
                    TempData["Error"] = "Không thể tải chi tiết yêu cầu hỗ trợ.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xem chi tiết HelpDesk");
                TempData["Error"] = "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}