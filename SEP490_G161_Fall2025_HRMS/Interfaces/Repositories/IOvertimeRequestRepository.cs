using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IOvertimeRequestRepository
    {
        Task<OvertimeRequest?> GetByIdAsync(int id);
        Task<IEnumerable<OvertimeRequestResponseDto>> GetRequestsByDeptHead(Guid currentEmpId);

        Task<IEnumerable<OvertimeRequestResponseDto>> GetRequestsForDirector();

        Task<IEnumerable<OvertimeRequestResponseDto>> GetRequestsByParentDeptHead(int departId, Guid currentEmpId);

        Task<IEnumerable<OvertimeRequestResponseDto>> GetPendingAsync();

        Task AddAsync(OvertimeRequestCreateDto request);
      
        Task ApproveAsync(OvertimeRequestApproveDto dto);

        Task RejectAsync(OvertimeRequestRejectDto dto);

        Task UpdateAsync(int requestId, OvertimeRequestCreateDto dto);

        Task DeleteAsync(int requestId);
        Task<IEnumerable<OvertimeRequestResponseDto>> GetByEmployeeIdAsync(Guid empId);


    }
}
