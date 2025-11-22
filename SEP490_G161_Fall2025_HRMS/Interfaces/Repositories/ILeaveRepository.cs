using SEP490_G161_Fall2025_HRMS.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
	public interface ILeaveRepository
	{
		Task<IEnumerable<LeaveDto>> GetAllAsync();
		Task<LeaveDto?> GetByIdAsync(int id);
		Task<bool> UpdateLeaveStatusAsync(UpdateLeaveStatusDto dto);
		Task<bool> AddLeaveAsync(CreateLeaveDto dto);
	}
}
