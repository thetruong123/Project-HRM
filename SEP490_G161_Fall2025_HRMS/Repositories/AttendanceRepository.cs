using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly HrmContext _context;
        public AttendanceRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<Attendance?> GetAttendanceById(int attendanceId)
        {
            var attendance = await _context.Attendances.FindAsync(attendanceId);
            if (attendance == null)
                throw new Exception($"Attendance record with ID {attendanceId} not found.");
            return attendance;
        }
        public async Task CreateTodayAttendanceForAllAsync()
        {
            //Đánh dấu những bản ghi chưa checkout của ngày hôm trước
            await MarkNotCheckedOutAsync();
            //Bắt đầu tạo bản ghi mới cho hôm nay
            var today = DateOnly.FromDateTime(DateTime.Now);
            var employees = await _context.Employees.ToListAsync();

            foreach (var emp in employees)
            {
                bool exists = await _context.Attendances
                    .AnyAsync(a => a.EmpId.Equals(emp.EmpId )&& a.AttDate == today);

                if (!exists)
                {
                    var record = new Attendance
                    {
                        EmpId = emp.EmpId,
                        AttDate = today,
                        Status = "Absent"
                    };
                    _context.Attendances.Add(record);
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task MarkNotCheckedOutAsync()
        {
            // Lấy toàn bộ bản ghi chưa checkout trước hôm nay
            var today = DateOnly.FromDateTime(DateTime.Now);
            var notCheckedOut = await _context.Attendances
                .Where(a => a.AttDate < today && a.CheckOut == null)
                .ToListAsync();

            foreach (var a in notCheckedOut)
                a.Status = "NotCheckOut";

            await _context.SaveChangesAsync();
        }
        public async Task<(string EmpNo, TimeOnly CheckInTime)> CheckIn(string empNo)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null) throw new Exception(MessageProvider.GetContent("MSG18", empNo));

            //Check Time 
            var timeStart = new TimeOnly(7, 0); // 7:00 AM  
            var timeEnd = new TimeOnly(8, 15); // 8:15 AM
            var now = TimeOnly.FromDateTime(DateTime.Now);
            var today = DateOnly.FromDateTime(DateTime.Now);
            //Check existed
            var record = await _context.Attendances.FirstOrDefaultAsync(a => a.EmpId == emp.EmpId && a.AttDate == today);
            //if not, create new 
            if (record == null)
            {
                record = new Attendance { EmpId = emp.EmpId, AttDate = today };
                _context.Attendances.Add(record);
            }
            if (record.CheckIn != null)
            {
                throw new Exception(MessageProvider.GetContent("MSG36", record.CheckIn));
            }
            if (now < timeStart)
                throw new Exception(MessageProvider.GetContent("MSG37"));

            record.CheckIn = now;
            record.Status = now <= timeEnd ? "Present" : "Late";
            await _context.SaveChangesAsync();
            return (emp.EmpNo, record.CheckIn.Value);
        }
        public async Task<(string EmpNo, TimeOnly CheckOutTime)> CheckOut(string empNo)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpNo == empNo);
            if (emp == null) throw new Exception(MessageProvider.GetContent("MSG18", empNo));

            var now = TimeOnly.FromDateTime(DateTime.Now);
            var today = DateOnly.FromDateTime(DateTime.Now);
            var startValid = new TimeOnly(17, 0); // 5:00 PM


            var record = await _context.Attendances
                                .FirstOrDefaultAsync(a => a.EmpId == emp.EmpId && a.AttDate == today);
            if (record == null)
                throw new Exception(MessageProvider.GetContent("MSG38"));
            if (record.CheckOut != null)
                throw new Exception(MessageProvider.GetContent("MSG39", record.CheckOut));
            if (now < startValid)
                throw new Exception(MessageProvider.GetContent("MSG40"));
            if(record.CheckIn == null)
        throw new Exception(MessageProvider.GetContent("MSG44")); // Chưa CheckIn thì không được CheckOut
            record.CheckOut = now;
            await _context.SaveChangesAsync();
            return (emp.EmpNo, record.CheckOut.Value);
        }

    }
}
