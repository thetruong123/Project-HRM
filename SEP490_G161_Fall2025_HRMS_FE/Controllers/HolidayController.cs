using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers; // Cần thêm cái này
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class HolidayController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _configuration; // <--- 1. Thêm Config

        // 2. Inject Configuration vào Constructor
        public HolidayController(IHttpClientFactory httpFactory, IConfiguration configuration)
        {
            _httpFactory = httpFactory;
            _configuration = configuration;
        }

        // 3. Sửa hàm tạo Client: Tự đọc URL và gắn Token
        private HttpClient CreateClient()
        {
            var client = _httpFactory.CreateClient(); // Không cần tên "HRMSApi" nữa

            // Đọc BaseUrl từ Config
            var baseUrl = _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            if (!baseUrl.EndsWith("/")) baseUrl += "/";
            client.BaseAddress = new Uri(baseUrl);

            // Gắn Token (cho đồng bộ với các Controller khác)
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null;
        }

        // ===================== INDEX =====================

        public async Task<IActionResult> Index()
        {
            var client = CreateClient();
            var holidays = new List<HolidaysViewModel>();

            try
            {
                // Sửa đường dẫn thành tương đối (bỏ chữ api/ nếu bên API không có, hoặc thêm vào tùy route của bạn)
                // Giả sử route bên backend là: api/Holidays
                var resp = await client.GetAsync("api/Holidays");

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync();
                    holidays = JsonSerializer.Deserialize<List<HolidaysViewModel>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể tải danh sách: " + ex.Message;
            }
            return View(holidays);
        }

        // ===================== CREATE =====================

        public IActionResult Create() => View(new HolidaysViewModel());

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

                var resp = await client.PostAsJsonAsync("api/Holidays", payload);

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, await resp.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Lỗi kết nối: " + ex.Message);
            }

            return View(model);
        }

        // ===================== EDIT =====================

        public async Task<IActionResult> Edit(int id)
        {
            var client = CreateClient();

            try
            {
                var resp = await client.GetAsync($"api/Holidays/{id}");

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (!resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                var json = await resp.Content.ReadAsStringAsync();
                var item = JsonSerializer.Deserialize<HolidaysViewModel>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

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

                var resp = await client.PutAsJsonAsync($"api/Holidays/{id}", payload);

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, await resp.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Lỗi kết nối: " + ex.Message);
            }

            return View(model);
        }

        // ===================== DELETE =====================

        public async Task<IActionResult> Delete(int id)
        {
            var client = CreateClient();

            try
            {
                var resp = await client.GetAsync($"api/Holidays/{id}");

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (!resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                var json = await resp.Content.ReadAsStringAsync();
                var item = JsonSerializer.Deserialize<HolidaysViewModel>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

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
                var resp = await client.DeleteAsync($"api/Holidays/{id}");

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                TempData["Error"] = "Xoá thất bại.";
            }
            catch
            {
                TempData["Error"] = "Lỗi kết nối khi xoá.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ===================== IMPORT =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import()
        {
            var client = CreateClient();

            try
            {
                var resp = await client.PostAsync("api/Holidays/import", null);

                var authCheck = CheckAuth(resp);
                if (authCheck != null) return authCheck;

                if (resp.IsSuccessStatusCode)
                {
                    var result = await resp.Content.ReadFromJsonAsync<ImportResult>();
                    TempData["Success"] = $"Import xong — imported: {result?.Imported ?? 0}, skipped: {result?.Skipped ?? 0}";
                }
                else
                {
                    TempData["Error"] = await resp.Content.ReadAsStringAsync();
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