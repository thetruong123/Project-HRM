using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class AdminDashboardRepository : IAdminDashboardRepository
    {
        private readonly HrmContext _context;

        public AdminDashboardRepository(HrmContext context)
        {
            _context = context;
        }

        // 🔹 Tổng số nhân viên
        public async Task<int> GetTotalEmployeesAsync()
            => await _context.Employees.Where(e=> e.Status =="Active").CountAsync();

        // 🔹 Tổng số nhân viên đang nghỉ phép hôm nay
        public async Task<int> GetOnLeaveAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return await _context.Leaves
                .CountAsync(l =>
                    l.Status == "Approved" &&
                    l.StartDate.HasValue &&
                    l.EndDate.HasValue &&
                    today >= l.StartDate.Value &&
                    today <= l.EndDate.Value
                );
        }

        // 🔹 Nhân viên mới trong tháng hiện tại và đang Active
        public async Task<int> GetNewHiresAsync()
        {
            var now = DateTime.Now;
            var firstDayOfMonth = new DateOnly(now.Year, now.Month, 1);
            var lastDayOfMonth = new DateOnly(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));

            return await _context.Employees
                .CountAsync(e =>
                    e.Status == "Active" &&                   // chỉ Active
                    e.HireDate.HasValue &&
                    e.HireDate.Value >= firstDayOfMonth &&
                    e.HireDate.Value <= lastDayOfMonth
                );
        }


        // 🔹 Tổng số phòng ban
        public async Task<int> GetTotalDepartmentsAsync()
            => await _context.Departments.Where(d => d.Status == "Active").CountAsync();

        // 🔹 Số lượt chấm công trễ hôm nay
        public async Task<int> GetLateAttendanceAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return await _context.Attendances
                .CountAsync(a => a.Status == "Late" && a.AttDate == today);
        }

        // 🔹 Cấu trúc phòng ban + số nhân viên mỗi phòng
        public async Task<IEnumerable<DepartmentSummaryDto>> GetDepartmentStructureAsync()
        {
            return await _context.Departments
                .Select(d => new DepartmentSummaryDto
                {
                    Name = d.Name,
                    EmployeeCount = d.Employees.Count()
                })
                .ToListAsync();
        }

        // 🔹 Dữ liệu lương (tổng Net theo tháng)
        public async Task<IEnumerable<PayrollMonthDto>> GetPayrollDataAsync()
        {
            return await _context.Payrolls
                .Where(p => p.PeriodStart.HasValue)
                .GroupBy(p => new
                {
                    Year = p.PeriodStart.Value.Year,
                    Month = p.PeriodStart.Value.Month
                })
                .Select(g => new PayrollMonthDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(x => x.Net ?? 0)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();
        }

        // 🔹 Top 5 nhân viên nghỉ phép nhiều nhất (theo số ngày)
        public async Task<IEnumerable<TopLeaveDto>> GetTopLeaveAsync()
        {
            // Bước 1: Load dữ liệu cần thiết từ DB
            var approvedLeaves = await _context.Leaves
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Dept)
                .Where(l => l.Status == "Approved" && l.Emp != null && l.Emp.Dept != null)
                .ToListAsync();

            // Bước 2: Xử lý logic grouping và tính toán trên C#
            var result = approvedLeaves
                .GroupBy(l => new
                {
                    EmployeeName = $"{l.Emp.FirstName} {l.Emp.LastName}".Trim(),
                    DepartmentName = l.Emp.Dept.Name
                })
                .Select(g => new TopLeaveDto
                {
                    EmployeeName = g.Key.EmployeeName,
                    Department = g.Key.DepartmentName,
                    Days = g.Sum(l =>
                        (l.StartDate.HasValue && l.EndDate.HasValue)
                            ? (l.EndDate.Value.DayNumber - l.StartDate.Value.DayNumber + 1)
                            : 0
                    )
                })
                .OrderByDescending(x => x.Days)
                .Take(5)
                .ToList();

            return result;
        }

    }
}
