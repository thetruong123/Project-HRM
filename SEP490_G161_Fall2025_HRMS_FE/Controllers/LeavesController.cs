using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
	public class LeavesController : Controller
	{
		private readonly HttpClient _httpClient;

		public LeavesController(IHttpClientFactory httpClientFactory)
		{
			_httpClient = httpClientFactory.CreateClient("HRMSApi");
		}

		// ============================================
		// ✅ Màn hình cho MANAGER
		// ============================================
		public async Task<IActionResult> Manager()
		{
			// Gọi API BE lấy toàn bộ danh sách đơn nghỉ
			var leaves = await _httpClient.GetFromJsonAsync<List<LeaveViewModel>>("Leaves/get-all");

			if (leaves == null)
				leaves = new List<LeaveViewModel>();

			// Lọc logic: Manager chỉ thấy đơn <= 3 ngày
			var result = leaves
				.Where(l => l.TotalDays <= 3)
				.OrderByDescending(l => l.StartDate)
				.ToList();

			return View(result);
		}

		// ============================================
		// ✅ Màn hình cho HR / Giám đốc
		// ============================================
		public async Task<IActionResult> Hr(string department = "", string status = "", string keyword = "")
		{
			var leaves = await _httpClient.GetFromJsonAsync<List<LeaveViewModel>>("Leaves/get-all");

			if (leaves == null)
				leaves = new List<LeaveViewModel>();

			var result = leaves
				.Where(l => l.TotalDays > 3)
				.Where(l => string.IsNullOrEmpty(department) || l.Department.Contains(department, StringComparison.OrdinalIgnoreCase))
				.Where(l => string.IsNullOrEmpty(status) || l.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
				.Where(l => string.IsNullOrEmpty(keyword) || l.EmployeeName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
				.OrderByDescending(l => l.StartDate)
				.ToList();

			return View(result);
		}
	}
}
