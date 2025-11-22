using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class HelpDeskController : Controller
    {
        private readonly HttpClient _http;
        private readonly string _apiBase = "https://localhost:7193/api/helpdesk";
        private readonly ILogger<HelpDeskController> _logger;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public HelpDeskController(IHttpClientFactory clientFactory, ILogger<HelpDeskController> logger)
        {
            _http = clientFactory.CreateClient();
            _logger = logger;

            _http.BaseAddress = new Uri("https://localhost:7193/");
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var token = "";
            try { token = new HttpContextAccessor().HttpContext?.Session.GetString("JwtToken") ?? ""; } catch { }
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // GET: /HelpDesk
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            _logger.LogInformation("Session UserRole: {UserRole}", userRole ?? "NULL");

            // Lấy EmpId từ session
            var empIdStr = HttpContext.Session.GetString("EmpId");
            if (!Guid.TryParse(empIdStr, out Guid empId) || empId == Guid.Empty)
            {
                ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                return View(new List<HelpDeskTicketVM>());
            }

            try
            {
                var res = await _http.GetAsync($"{_apiBase}/mytickets/{empId}");
                if (!res.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Không thể tải danh sách yêu cầu hỗ trợ.";
                    return View(new List<HelpDeskTicketVM>());
                }

                var json = await res.Content.ReadAsStringAsync();
                var tickets = JsonSerializer.Deserialize<List<HelpDeskTicketVM>>(json, _jsonOptions) ?? new List<HelpDeskTicketVM>();
                return View(tickets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gọi API helpdesk");
                ViewBag.Error = "Không thể tải danh sách yêu cầu hỗ trợ.";
                return View(new List<HelpDeskTicketVM>());
            }
        }

        // GET: /HelpDesk/Create
        [HttpGet]
        public IActionResult Create() => View();

        // POST: /HelpDesk/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HelpDeskTicketVM ticket)
        {
            if (!ModelState.IsValid)
                return View(ticket);

            var empIdStr = HttpContext.Session.GetString("EmpId");
            if (!Guid.TryParse(empIdStr, out Guid empId) || empId == Guid.Empty)
            {
                ViewBag.Error = "Không xác định được nhân viên.";
                return View(ticket);
            }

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
                    ViewBag.Error = "Không thể tạo yêu cầu hỗ trợ.";
                    return View(ticket);
                }

                // Sau khi tạo xong, redirect về Index để tránh lỗi model type
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo yêu cầu HelpDesk");
                ViewBag.Error = "Đã xảy ra lỗi khi gửi yêu cầu hỗ trợ.";
                return View(ticket);
            }
        }

        // GET: /HelpDesk/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                ViewBag.Error = "ID yêu cầu không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var res = await _http.GetAsync($"{_apiBase}/detail/{id}");
                if (!res.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Không tìm thấy yêu cầu hỗ trợ này.";
                    return RedirectToAction(nameof(Index));
                }

                var json = await res.Content.ReadAsStringAsync();
                var detail = JsonSerializer.Deserialize<HelpDeskTicketDetailVM>(json, _jsonOptions);

                if (detail == null)
                {
                    ViewBag.Error = "Không thể tải chi tiết yêu cầu hỗ trợ.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xem chi tiết HelpDesk");
                ViewBag.Error = "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
