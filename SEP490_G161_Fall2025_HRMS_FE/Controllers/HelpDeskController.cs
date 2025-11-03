using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
	// ❌ KHÔNG cần [Route] ở đây để tránh trùng endpoint
	public class HelpDeskController : Controller
	{
		private readonly HttpClient _http;
		private readonly string _apiBase = "https://localhost:7193/api/helpdesk";
        private readonly ILogger<HelpDeskController> _logger;
        public HelpDeskController(IHttpClientFactory clientFactory, ILogger<HelpDeskController> logger)
        {
            _http = clientFactory.CreateClient();
            _logger = logger;
        }

        // ✅ GET: /HelpDesk
        // Cho phép empId null để vào trang không lỗi
        [HttpGet]
		public async Task<IActionResult> Index(Guid? empId)
		{
		
            var userRole = HttpContext.Session.GetString("UserRole");
            var userEmail = HttpContext.Session.GetString("UserEmail");
            _logger.LogInformation("Session UserRole: {UserRole}", userRole ?? "NULL");
            _logger.LogInformation("Session UserEmail: {UserEmail}", userEmail ?? "NULL");
            // Gọi API BE
            var res = await _http.GetAsync($"{_apiBase}/mytickets/{empId}");
			if (!res.IsSuccessStatusCode)
				return View(new List<HelpDeskTicketVM>());

			var json = await res.Content.ReadAsStringAsync();
			var tickets = JsonSerializer.Deserialize<List<HelpDeskTicketVM>>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

			return View(tickets);
		}

		// ✅ GET: /HelpDesk/Create
		[HttpGet]
		public IActionResult Create() => View();

		// ✅ POST: /HelpDesk/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(HelpDeskTicketVM ticket, Guid empId)
		{
			try
			{
				var dto = new
				{
					EmpId = empId,
					Title = ticket.Title,
					Description = ticket.Description,
					Status = "Pending"
				};

				var res = await _http.PostAsJsonAsync($"{_apiBase}/create", dto);
				var message = await res.Content.ReadAsStringAsync();

				TempData["Message"] = message;
				return RedirectToAction(nameof(Index), new { empId });
			}
			catch
			{
				TempData["Message"] = "Đã xảy ra lỗi khi gửi yêu cầu hỗ trợ.";
				return View(ticket);
			}
		}

		// ✅ GET: /HelpDesk/Details/{id}
		[HttpGet]
		public async Task<IActionResult> Details(int id)
		{
			try
			{
				// kiểm tra id hợp lệ
				if (id <= 0)
				{
					TempData["Error"] = "ID yêu cầu không hợp lệ.";
					return RedirectToAction(nameof(Index));
				}

				var res = await _http.GetAsync($"{_apiBase}/detail/{id}");
				if (!res.IsSuccessStatusCode)
				{
					TempData["Error"] = "Không tìm thấy yêu cầu hỗ trợ này.";
					return RedirectToAction(nameof(Index));
				}

				var json = await res.Content.ReadAsStringAsync();
				var detail = JsonSerializer.Deserialize<HelpDeskTicketDetailVM>(json, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});

				if (detail == null)
				{
					TempData["Error"] = "Không thể tải chi tiết yêu cầu hỗ trợ.";
					return RedirectToAction(nameof(Index));
				}

				return View(detail);
			}
			catch (HttpRequestException)
			{
				TempData["Error"] = "Không thể kết nối đến máy chủ. Vui lòng kiểm tra backend.";
				return RedirectToAction(nameof(Index));
			}
			catch (Exception)
			{
				TempData["Error"] = "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại.";
				return RedirectToAction(nameof(Index));
			}
		}
	}
}
