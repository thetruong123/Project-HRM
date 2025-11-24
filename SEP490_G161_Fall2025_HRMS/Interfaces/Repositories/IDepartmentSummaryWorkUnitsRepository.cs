using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IDepartmentSummaryWorkUnitsRepository
    {
        Task<List<DepartmentSummaryWorkUnit>> GetAllSummary(Guid directorId, int? month, int? inputYear);
        Task<OperationResult> ApproveDeptSummary(Guid directorId, int deptSummaryId, bool isApprove);
    }
}
