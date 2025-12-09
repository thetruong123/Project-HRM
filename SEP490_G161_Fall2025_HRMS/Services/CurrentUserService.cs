using Microsoft.Extensions.Primitives;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string? UserId
        {
            get
            {
                // Lấy User ID từ Claim (thường là "sub" hoặc "nameid" trong JWT/Cookie)
                var id = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

                // Nếu bạn dùng tên Claim khác (ví dụ "UserId") thì sửa dòng trên thành:
                // var id = _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;

                return id;
            }
        }
        public string? IpAddress
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null) return null;

                // 1. Ưu tiên lấy IP thật nếu web chạy sau Proxy (Nginx/IIS/Cloudflare)
                // Header này chứa chuỗi IP: "ClientIP, Proxy1, Proxy2..."
                if (httpContext.Request.Headers.TryGetValue("X-Forwarded-For", out StringValues forwardedIps))
                {
                    // Lấy cái IP đầu tiên trong chuỗi
                    return forwardedIps.FirstOrDefault();
                }

                // 2. Nếu không có Proxy thì lấy IP kết nối trực tiếp
                return httpContext.Connection.RemoteIpAddress?.ToString();
            }
        }
        public string? UserAgent
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext == null) return null;

                // Dùng TryGetValue để an toàn hơn, tránh lỗi nếu Header không tồn tại
                if (httpContext.Request.Headers.TryGetValue("User-Agent", out StringValues userAgent))
                {
                    return userAgent.ToString();
                }

                return "Unknown"; // Hoặc trả về null tùy bạn
            }
        }
    }
}
