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
                var now = DateTime.Now;
                var midnight = DateTime.Today.AddDays(1);
                await Task.Delay(midnight - now, stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<HrmContext>();

                var yesterday = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
                var yRecords = await db.Attendances
                    .Where(a => a.AttDate == yesterday && a.CheckOut == null)
                    .ToListAsync(stoppingToken);

                foreach (var a in yRecords)
                    if (a.Status != "Absent" && a.CheckOut == null)
                        a.Status += ", NotCheckOut";

                var today = DateOnly.FromDateTime(DateTime.Today);
                if (!await db.Attendances.AnyAsync(a => a.AttDate == today, stoppingToken))
                {
                    var emps = await db.Employees.ToListAsync(stoppingToken);
                    db.Attendances.AddRange(
                        emps.Select(e => new Attendance
                        {
                            EmpId = e.EmpId,
                            AttDate = today,
                            Status = "Absent"
                        })
                    );
                }

                await db.SaveChangesAsync(stoppingToken);
            }
        }
    }
}
