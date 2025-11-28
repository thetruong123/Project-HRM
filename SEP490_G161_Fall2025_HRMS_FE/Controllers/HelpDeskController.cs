using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class HelpDeskController : Controller
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "https://localhost:7193/api/helpdesk";
        private readonly ILogger<HelpDeskController> _logger;

        public HelpDeskController(IHttpClientFactory clientFactory, ILogger<HelpDeskController> logger)
        {
            _http = clientFactory.CreateClient();
            _logger = logger;

            _http.BaseAddress = new Uri("https://localhost:7193/");
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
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
                var res = await _http.GetAsync($"{_apiBase}/mytickets/{empId}");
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
            if (!Guid.TryParse(empIdClaim, out Guid empId) || empId == Guid.Empty)
            {
                TempData["Error"] = "Không xác định được nhân viên.";
                return View(ticket);
            }

            if (!ModelState.IsValid)
                return View(ticket);

            var dto = new
            {
                EmpId = empId,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = "Pending"
            };

            try
            {
                var res = await _http.PostAsJsonAsync($"{_apiBase}/create", dto);
                if (!res.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tạo yêu cầu hỗ trợ.";
                    return View(ticket);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo yêu cầu HelpDesk");
                TempData["Error"] = "Đã xảy ra lỗi khi gửi yêu cầu hỗ trợ.";
                return View(ticket);
            }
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
                var res = await _http.GetAsync($"{_apiBase}/detail/{id}");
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
