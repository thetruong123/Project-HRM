using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IEmployeeRawRepository
    {
        // Tạo hồ sơ raw (chỉ nhân viên tự tạo)
        Task<EmployeeProfileRaw> CreateAsync( EmployeeProfileRawCreateDto dto);

        // Lấy hồ sơ raw theo EmpId (để xem form của chính mình)
        Task<EmployeeProfileRaw?> GetByEmpIdAsync(Guid empId);

        // Lấy theo id (admin/reviewer)
        Task<EmployeeProfileRaw?> GetByIdAsync(int id);

        // Reviewer duyệt hồ sơ
        Task ReviewAsync(int id, Guid reviewerId, string status, string? comment);

        // Lock hồ sơ để chờ xử lý
        Task LockAsync(int id);

        // Unlock hồ sơ
        Task UnlockAsync(int id);

        // Lấy tất cả hồ sơ đang pending
      Task<IEnumerable<EmployeeProfileRawResponseDto>> GetPendingAsync();

        // Xoá hồ sơ raw (nếu cần)
        Task DeleteAsync(int id);
    }
}
