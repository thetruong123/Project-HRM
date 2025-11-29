using Microsoft.AspNetCore.Http;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    /// <summary>
    /// Repository quản lý chứng chỉ nhân viên
    /// </summary>
    public interface IEmployeeCertificationRepository
    {
        /// <summary>
        /// Lấy chứng chỉ theo Id (DTO)
        /// </summary>
        Task<EmployeeCertificationDtos?> GetByIdAsync(int id);

        /// <summary>
        /// Lấy danh sách chứng chỉ của 1 nhân viên
        /// </summary>
        Task<List<EmployeeCertificationDtos>> GetByEmployeeIdAsync(Guid empId);

        /// <summary>
        /// Thêm chứng chỉ mới cho nhân viên kèm file (ảnh hoặc PDF)
        /// </summary>
        Task<OperationResult> AddCertificationAsync(
            Guid empId,
            IFormFile file,
            string certificationName,
            string type,
            string issuingOrganization,
            DateOnly issueDate,
            DateOnly? expirationDate = null,
            string? description = null
        );

        /// <summary>
        /// Cập nhật chứng chỉ, có thể kèm file mới
        /// </summary>
        Task<OperationResult> UpdateCertificationAsync(
            int id,
            EmployeeCertification cert,
            IFormFile? file = null
        );

        /// <summary>
        /// Xoá chứng chỉ theo Id
        /// </summary>
        Task<OperationResult> DeleteAsync(int id);
    }
}
