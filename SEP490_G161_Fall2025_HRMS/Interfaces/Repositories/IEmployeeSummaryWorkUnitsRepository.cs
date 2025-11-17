using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IEmployeeSummaryWorkUnitsRepository
    {
        Task<OperationResult> CreateSummary(Guid managerId, int month, int? year);
        Task<List<EmployeeSummaryWorkUnit>> GetAllSummary(Guid managerId, int? month, int? year);
        Task<OperationResult> ApproveEmpSummary(Guid managerId, int summaryId, bool isApprove);
        Task<OperationResult> SendSummaryToDirector(Guid managerId, int month, int? inputYear );
    }
}
