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
        public async Task<IActionResult> Index(DateTime? date)
        {
            // 1. Nếu không chọn ngày, mặc định là hôm nay
            var searchDate = date ?? DateTime.Now;

            // 2. Gọi API thông qua hàm có sẵn trong BaseController
            // Format ngày tháng yyyy-MM-dd để truyền lên URL query string
            string apiPath = $"api/AuditLog/logs?date={searchDate:yyyy-MM-dd}";

            var logs = await GetApiDataAsync<List<AuditLogViewModel>>(apiPath);

            // 3. Xử lý dữ liệu hiển thị
            // Nếu API lỗi hoặc không trả về dữ liệu, khởi tạo list rỗng để View không bị lỗi Null
            if (logs == null)
            {
                logs = new List<AuditLogViewModel>();
            }

            // Truyền ngày đã chọn sang View để hiển thị lại trên ô input
            ViewBag.SearchDate = searchDate;

            return View(logs);
        }
    }
}
