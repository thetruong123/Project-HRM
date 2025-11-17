using SEP490_G161_Fall2025_HRMS.Dtos;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IAdminDashboardRepository
    {
        Task<int> GetTotalEmployeesAsync();
        Task<int> GetOnLeaveAsync();
        Task<int> GetNewHiresAsync();
        Task<int> GetTotalDepartmentsAsync();
        Task<int> GetLateAttendanceAsync();

        Task<IEnumerable<DepartmentSummaryDto>> GetDepartmentStructureAsync();
        Task<IEnumerable<PayrollMonthDto>> GetPayrollDataAsync();
        Task<IEnumerable<TopLeaveDto>> GetTopLeaveAsync();
    }

}
