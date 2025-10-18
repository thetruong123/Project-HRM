using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IAttendanceRepository
    {
        Task<Attendance?> GetAttendanceById(int attendanceId);
        Task CreateTodayAttendanceForAllAsync();
        Task MarkNotCheckedOutAsync();
        Task<(string EmpNo, TimeOnly CheckInTime)> CheckIn(string empNo);
        Task<(string EmpNo, TimeOnly CheckOutTime)> CheckOut(string empNo);
    }
}
