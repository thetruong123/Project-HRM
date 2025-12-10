using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class SystemLogController : BaseController
    {
        public SystemLogController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
       : base(httpClientFactory, configuration)
        {
        }
        [HttpGet]
        public async Task<IActionResult> Index(DateTime? date, string? logAction, int pageIndex = 1)
        {
            int pageSize = 20; // Mặc định 20 dòng/trang
            var searchDate = date ?? DateTime.Now;

            // 1. Build URL gọi API kèm các tham số
            string apiPath = $"api/AuditLog/logs?date={searchDate:yyyy-MM-dd}&pageIndex={pageIndex}&pageSize={pageSize}";

            if (!string.IsNullOrEmpty(logAction))
            {
                apiPath += $"&action={logAction}";
            }

            // 2. Gọi API (Lưu ý: Kiểu dữ liệu nhận về giờ là PagedResult<AuditLogViewModel>)
            var result = await GetApiDataAsync<PagedResult<AuditLogViewModel>>(apiPath);

            // 3. Xử lý trường hợp null (API lỗi hoặc không kết nối được)
            if (result == null)
            {
                result = new PagedResult<AuditLogViewModel>
                {
                    Items = new List<AuditLogViewModel>(),
                    PageIndex = 1,
                    PageSize = pageSize,
                    TotalCount = 0
                };
            }

            // 4. Truyền dữ liệu lại cho View để giữ trạng thái Filter
            ViewBag.SearchDate = searchDate;
            ViewBag.CurrentAction = logAction; // Để cái Dropdown biết đang chọn cái gì

            // Vì class PagedResult của web m đang dùng "TotalPages { get; set; }" (không tự tính)
            // Nên nếu API không trả về TotalPages (hoặc tính sai), ta tính lại cho chắc ăn
            if (result.TotalCount > 0 && result.TotalPages == 0)
            {
                result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);
            }

            return View(result); // Model truyền sang View giờ là PagedResult, không phải List nữa
        }
    }
}
