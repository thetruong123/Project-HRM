using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IEmployeeRawRepository
    {
        // Tạo hồ sơ raw (chỉ nhân viên tự tạo)
        Task<EmployeeProfileRaw> CreateAsync( EmployeeProfileRawCreateDto dto);

        // Lấy hồ sơ raw theo EmpId (để xem form của chính mình)
        Task<List<EmployeeProfileRawDto>> GetByEmpIdAsync(Guid empId);

        // Lấy theo id (admin/reviewer)
        Task<EmployeeProfileRaw?> GetByIdAsync(int id);

        // Reviewer duyệt hồ sơ
        Task ReviewAsync(int id, Guid reviewerId, string status, string? comment);

       
        // Lấy tất cả hồ sơ đang pending
      Task<IEnumerable<EmployeeProfileRawResponseDto>> GetPendingAsync();

        // Xoá hồ sơ raw (nếu cần)
        Task DeleteAsync(int id);

        Task<bool> UpdateAsync(int id, EmployeeProfileRawUpdateDto dto);

    }
}
