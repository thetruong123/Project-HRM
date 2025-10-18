using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Models;
using System;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class DailyAttendanceService : BackgroundService
    {
        //create new scope Dependency Injection
        private readonly IServiceScopeFactory _scopeFactory;

        public DailyAttendanceService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Tính toán thời gian chờ đến 00:00 hôm sau
                var now = DateTime.Now;
                var target = DateTime.Today.AddDays(1).AddHours(0); // 00:00 hôm sau
                var delay = target - now;
                await Task.Delay(delay, stoppingToken);
                // Thực hiện công việc vào lúc 00:00
                //Tạo scrope mới để lấy DbContext
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<HrmContext>();
                //Cập nhật NotCheckOut cho các bản ghi ngày hôm trước
                var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
                var notCheckedOut = await db.Attendances
                    .Where(a => a.AttDate == yesterday && a.CheckOut == null)
                    .ToListAsync();

                foreach (var a in notCheckedOut)
                    a.Status = "NotCheckOut";

                //Kiểm tra và thêm bản ghi điểm danh với trạng thái "Vắng mặt" cho tất cả nhân viên
                var today = DateOnly.FromDateTime(DateTime.Today);
                var existing = await db.Attendances.AnyAsync(a => a.AttDate == today);
                if (!existing)
                {
                    var employees = await db.Employees.ToListAsync();
                    var records = employees.Select(e => new Attendance
                    {
                        EmpId = e.EmpId,
                        AttDate = today,
                        Status = "Absent"
                    }).ToList();
                    db.Attendances.AddRange(records);
                    await db.SaveChangesAsync();
                }
            }
        }
    }
}
