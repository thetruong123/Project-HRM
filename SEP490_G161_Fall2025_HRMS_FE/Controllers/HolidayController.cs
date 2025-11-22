using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
	public class HolidayController : Controller
	{
		private readonly IHttpClientFactory _httpFactory;

		public HolidayController(IHttpClientFactory httpFactory)
		{
			_httpFactory = httpFactory;
		}

		private HttpClient CreateClient() => _httpFactory.CreateClient("HRMSApi");

		// GET: /HolidayView
		public async Task<IActionResult> Index()
		{
			var client = CreateClient();
			var holidays = new List<HolidaysViewModel>();
			try
			{
				var resp = await client.GetFromJsonAsync<List<HolidaysViewModel>>("Holidays");
				if (resp != null) holidays = resp;
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Không thể tải danh sách: " + ex.Message;
			}
			return View(holidays);
		}

		// GET: /HolidayView/Create
		public IActionResult Create()
		{
			return View(new HolidaysViewModel());
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(HolidaysViewModel model)
		{
			if (!ModelState.IsValid) return View(model);
			var client = CreateClient();

			try
			{
				var payload = new
				{
					Name = model.Name,
					Date = model.Date.ToString("yyyy-MM-dd"),
					Description = model.Description
				};

				var resp = await client.PostAsJsonAsync("Holidays", payload);
				if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

				var body = await resp.Content.ReadAsStringAsync();
				ModelState.AddModelError(string.Empty, "Lỗi khi tạo: " + body);
			}
			catch (Exception ex)
			{
				ModelState.AddModelError(string.Empty, "Lỗi kết nối: " + ex.Message);
			}
			return View(model);
		}

		// GET: /HolidayView/Edit/{id}
		public async Task<IActionResult> Edit(int id)
		{
			var client = CreateClient();
			try
			{
				var item = await client.GetFromJsonAsync<HolidaysViewModel>($"Holidays/{id}");
				if (item == null) return RedirectToAction(nameof(Index));
				return View(item);
			}
			catch
			{
				TempData["Error"] = "Không thể tải thông tin để sửa.";
				return RedirectToAction(nameof(Index));
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, HolidaysViewModel model)
		{
			if (!ModelState.IsValid) return View(model);
			var client = CreateClient();

			try
			{
				var payload = new
				{
					Name = model.Name,
					Date = model.Date.ToString("yyyy-MM-dd"),
					Description = model.Description
				};
				var resp = await client.PutAsJsonAsync($"Holidays/{id}", payload);
				if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));

				var body = await resp.Content.ReadAsStringAsync();
				ModelState.AddModelError(string.Empty, "Lỗi khi cập nhật: " + body);
			}
			catch (Exception ex)
			{
				ModelState.AddModelError(string.Empty, "Lỗi kết nối: " + ex.Message);
			}
			return View(model);
		}

		// GET: /HolidayView/Delete/{id}
		public async Task<IActionResult> Delete(int id)
		{
			var client = CreateClient();
			try
			{
				var item = await client.GetFromJsonAsync<HolidaysViewModel>($"Holidays/{id}");
				if (item == null) return RedirectToAction(nameof(Index));
				return View(item);
			}
			catch
			{
				TempData["Error"] = "Không thể tải thông tin để xoá.";
				return RedirectToAction(nameof(Index));
			}
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var client = CreateClient();
			try
			{
				var resp = await client.DeleteAsync($"Holidays/{id}");
				if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
				TempData["Error"] = "Xoá thất bại.";
			}
			catch
			{
				TempData["Error"] = "Lỗi kết nối khi xoá.";
			}
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Import()
		{
			var client = CreateClient();
			try
			{
				var resp = await client.PostAsync("Holidays/import", null);
				if (resp.IsSuccessStatusCode)
				{
					var result = await resp.Content.ReadFromJsonAsync<ImportResult>();
					TempData["Success"] = $"Import xong — imported: {result?.Imported ?? 0}, skipped: {result?.Skipped ?? 0}";
				}
				else
				{
					var body = await resp.Content.ReadAsStringAsync();
					TempData["Error"] = "Import thất bại: " + body;
				}
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Lỗi khi import: " + ex.Message;
			}
			return RedirectToAction(nameof(Index));
		}

		private class ImportResult
		{
			public int Imported { get; set; }
			public int Skipped { get; set; }
		}
	}
}
