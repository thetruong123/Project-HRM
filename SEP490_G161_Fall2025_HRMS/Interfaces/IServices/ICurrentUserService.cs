namespace SEP490_G161_Fall2025_HRMS.Interfaces.IServices
{
    public interface ICurrentUserService
    {
        string? UserId { get; } // Lấy UserId từ Token/Session
        string? IpAddress { get; } // Lấy IP người dùng
        string? UserAgent { get; } // Lấy trình duyệt
    }
}
