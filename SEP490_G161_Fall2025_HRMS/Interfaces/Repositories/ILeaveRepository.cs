using SEP490_G161_Fall2025_HRMS.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
	public interface ILeaveRepository
	{
       Task<IEnumerable<LeaveDto>> GetByDepartForManager(int? deptId, Guid? empId);
        Task<IEnumerable<LeaveDto>> GetLeavesOfParentDeptAndChildHeads(int parentDeptId);


        Task<IEnumerable<LeaveDto>> GetForDirector();

        Task<LeaveDto?> GetByIdAsync(int id);
		Task<bool> UpdateLeaveStatusAsync(int leaveId, string status, Guid approverId, string? RejectReason);

        Task<bool> AddLeaveAsync(CreateLeaveDto dto);

        Task<IEnumerable<LeaveDto>> GetByEmpId(Guid empId);

        Task<IEnumerable<LeaveDto>> GetApprovedLeavesByDeptId(int deptId);
    }
}
