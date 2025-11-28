using Microsoft.AspNetCore.Http;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IEmployeeCertificationRawRepository
    {
        Task<OperationResult> CreateRequestAsync(
    Guid empId,
    Guid? reviewerId,
    IFormFile file,
    string certificationName,
    string type,
    string action,
    string issuingOrganization,
    DateOnly issueDate,
    DateOnly? expirationDate = null,
    string? description = null,
    int? targetCertificationId = null, 
    string? reviewcomment = null
);

        Task<bool> ReviewAsync(int rawId, string status, string? comment, Guid reviewerId);

        Task<List<EmployeeCertificationRawResponseDto>> GetByEmployeeAsync(Guid empId);

        Task<EmployeeCertificationRawResponseDto?> GetByIdAsync(int id);
    }

}
