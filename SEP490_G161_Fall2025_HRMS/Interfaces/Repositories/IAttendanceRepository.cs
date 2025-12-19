using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IAttendanceRepository
    {
        Task<Attendance?> GetAttendanceById(int attendanceId);
        Task<List<DailyAttendanceDto>> GetDailyAttendancesByDepartment(Guid loggedInEmpId, DateOnly date);
        Task<List<DailyAttendanceDto>> GetAttendanceByEmpId(Guid empId, int month, int year);
        Task<List<MonthlySummaryDto>> GetMonthlySummary(Guid loggedInEmpId, int month, int year);
        Task<OperationResult> SaveWorkUnit(Guid loggedInUser, Guid targetEmpId, DateOnly date, float workUnits, string symbol, string reason);
        Task CreateTodayAttendanceForAllAsync();
        Task MarkNotCheckedOutAsync();
        Task<byte[]> ExportMonthlySummaryToExcel(Guid loggedInEmpId, int month, int year);
        Task<(string EmpNo, TimeOnly CheckInTime)> CheckIn(string empNo);
        Task<(string EmpNo, TimeOnly CheckOutTime,float TotalHours)> CheckOut(string empNo);
    }
}
