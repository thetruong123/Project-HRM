using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IAttendanceRepository
    {
        Task<Attendance?> GetAttendanceById(int attendanceId);
        Task<OperationResult> AddWorkUnits(Guid CheckedId, int attId, float workUnits, string? reason);
        Task<OperationResult> UpdateWorkUnits(Guid CheckedId, int attId, float workUnits, string reason);
        Task<List<DailyAttendanceDto>> GetDailyAttendancesByDepartment(Guid loggedInEmpId, DateOnly date);
        Task<List<DailyAttendanceDto>> GetAttendanceByEmpId(Guid empId, int month, int year);
        Task CreateTodayAttendanceForAllAsync();
        Task MarkNotCheckedOutAsync();
        Task<(string EmpNo, TimeOnly CheckInTime)> CheckIn(string empNo);
        Task<(string EmpNo, TimeOnly CheckOutTime,float TotalHours)> CheckOut(string empNo);
    }
}
