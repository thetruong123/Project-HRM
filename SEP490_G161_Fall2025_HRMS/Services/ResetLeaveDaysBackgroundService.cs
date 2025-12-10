using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class ResetLeaveDaysBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ResetLeaveDaysBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = GetNextRunDateTime(now);

                var delay = nextRun - now;
                if (delay.TotalMilliseconds > 0)
                    await Task.Delay(delay, stoppingToken);

                await ResetLeaveDaysAsync();
            }
        }

        // Chạy vào 00:00 ngày 01/01 mỗi năm
        private DateTime GetNextRunDateTime(DateTime now)
        {
            int year = now.Year;

            var next = new DateTime(year, 1, 1, 0, 0, 0);
            if (now >= next)
                next = new DateTime(year + 1, 1, 1, 0, 0, 0);

            return next;
        }

        private async Task ResetLeaveDaysAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HrmContext>();

            var employees = await context.Employees.Where(e => e.Status == "Active").ToListAsync();

            var yearStart = new DateTime(DateTime.Now.Year, 1, 1);
            var yearEnd = new DateTime(DateTime.Now.Year, 12, 31);

            foreach (var emp in employees)
            {
                if (emp.HireDate == null)
                {
                    emp.remainingLeaveDays = 0;
                    continue;
                }

                var hireDate = emp.HireDate.Value.ToDateTime(new TimeOnly(0, 0));

                // =====================================
                // 1. TÍNH SỐ NĂM LÀM VIỆC (THÂM NIÊN)
                // =====================================
                int yearsWorked = yearStart.Year - hireDate.Year;

                if (yearStart < hireDate.AddYears(yearsWorked))
                    yearsWorked--;

                if (yearsWorked < 0)
                    yearsWorked = 0;

                // =====================================
                // 2. TÍNH THÂM NIÊN THEO LUẬT
                // =====================================
                int seniorityBonus = 0;

                if (yearsWorked >= 6)
                {
                    // +1 ở năm thứ 6, +2 ở năm 11, +3 ở năm 16…
                    seniorityBonus = 1 + (yearsWorked - 6) / 5;
                }

                int standardLeaveDays = 12;
                double annualLeave = standardLeaveDays + seniorityBonus;

                // =====================================
                // 3. TÍNH SỐ THÁNG SẼ LÀM TRONG NĂM (monthsForYear)
                // =====================================
                int monthsForYear;

                if (hireDate < yearStart)
                {
                    // Nhân viên đã vào trước 01/01 → được tính đủ 12 tháng
                    monthsForYear = 12;
                }
                else
                {
                    // Nhân viên vào TRONG NĂM → tính từ hireDate đến 31/12
                    monthsForYear = (yearEnd.Year - hireDate.Year) * 12 +
                                    (yearEnd.Month - hireDate.Month);

                    // Điều chỉnh nếu ngày hire lớn hơn ngày cuối tháng
                    if (yearEnd.Day < hireDate.Day)
                        monthsForYear--;

                    if (monthsForYear < 0)
                        monthsForYear = 0;

                    if (monthsForYear > 12)
                        monthsForYear = 12;
                }

                // =====================================
                // 4. TÍNH NGÀY PHÉP THEO TỶ LỆ
                // =====================================
                double rawLeave = annualLeave * monthsForYear / 12.0;

                int finalLeave =
                    (int)Math.Round(rawLeave, MidpointRounding.AwayFromZero);

                emp.remainingLeaveDays = finalLeave;
            }

            await context.SaveChangesAsync();
        }

    }
}
