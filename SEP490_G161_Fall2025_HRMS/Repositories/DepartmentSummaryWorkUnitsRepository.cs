using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class DepartmentSummaryWorkUnitsRepository : IDepartmentSummaryWorkUnitsRepository
    {
        private readonly HrmContext _context;
        private readonly Guid adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public DepartmentSummaryWorkUnitsRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<List<DeptSummaryDto>> GetAllSummary(Guid directorId, int? month, int? inputYear)
        {
            int year = inputYear ?? DateTime.Now.Year;
            // Kiểm tra quyền truy cập ( chỉ có admin và director mới được truy cập)
            var director = await GetEmployee(directorId);
            if (director == null || !HasPermission(director))
                throw new Exception("");

            var query = _context.DepartmentSummaryWorkUnits.Include(d => d.Dept)
                                .Where(d => d.Year == year);

            if (month != null)
            {
                if (month < 1 || month > 12)
                    throw new Exception("");

                query = query.Where(s => s.Month == month.Value);
            }

            var summary = await query.ToListAsync();

            return summary.Select(item => new DeptSummaryDto
            {
                Id = item.Id,
                DeptId = item.DeptId,
                DeptName = item.Dept.Name,
                Abbreviation = item.Dept.Abbreviation,
                Year = item.Year,
                Month = item.Month,
                TotalWorkUnits = item.TotalWorkUnits,
                AcceptedByDirector = item.AcceptedByDirector,
                IsLocked = item.IsLocked
                
            }).ToList();
        }
        public async Task<OperationResult> ApproveDeptSummary(Guid directorId, int deptSummaryId, bool isApprove)
        {
            // Kiểm tra quyền truy cập ( chỉ có admin và director mới được truy cập)
            var director = await GetEmployee(directorId);
            if (director == null || !HasPermission(director))
                return new OperationResult { Success = false, Message = "Không có quyền." };

            var deptSummary = await _context.DepartmentSummaryWorkUnits
                                            .FirstOrDefaultAsync(s => s.Id == deptSummaryId);

            if (deptSummary == null)
                return new OperationResult { Success = false, Message = "Không tìm thấy bản tổng hợp." };

            deptSummary.AcceptedByDirector = isApprove;
            _context.DepartmentSummaryWorkUnits.Update(deptSummary);

            // Update các EmployeeSummary liên quan
            var empSummary = _context.EmployeeSummaryWorkUnits
                                           .Where(e => e.DeptId == deptSummary.DeptId
                                                   && e.Year == deptSummary.Year
                                                   && e.Month == deptSummary.Month);
            if (isApprove) empSummary = empSummary.Where(e => e.isSubmitted == true);
            await  empSummary.ToListAsync();
            foreach (var emp in empSummary)
            {
                emp.AcceptedByDirector = isApprove;
                emp.isSubmitted = false;
                _context.EmployeeSummaryWorkUnits.Update(emp);
            }

            await _context.SaveChangesAsync();

            return new OperationResult { Success = true, Message = "Cập nhật thành công." };
        }
        public async Task<OperationResult> LockDeptSummary(Guid directorId, int deptSummaryId, bool isLock)
        {
            // Kiểm tra quyền truy cập ( chỉ có admin và director mới được truy cập)
            var director = await GetEmployee(directorId);
            if (director == null || !HasPermission(director))
                return new OperationResult { Success = false, Message = "Không có quyền." };

            var deptSummary = await _context.DepartmentSummaryWorkUnits
                                            .FirstOrDefaultAsync(s => s.Id == deptSummaryId);

            if (deptSummary == null)
                return new OperationResult { Success = false, Message = "Không tìm thấy bản tổng hợp." };

            if (!deptSummary.AcceptedByDirector)
                return new OperationResult { Success = false, Message = "Chưa được giám đốc duyệt nên không thể khóa." };
            // Update các EmployeeSummary liên quan
            var empSummary = await _context.EmployeeSummaryWorkUnits
                                           .Where(e => e.DeptId == deptSummary.DeptId
                                                   && e.Year == deptSummary.Year
                                                   && e.Month == deptSummary.Month)
                                           .ToListAsync();
            deptSummary.IsLocked = isLock;
            _context.DepartmentSummaryWorkUnits.Update(deptSummary);
            foreach (var emp in empSummary)
            {
                emp.isLocked = isLock;
                _context.EmployeeSummaryWorkUnits.Update(emp);
            }

            await _context.SaveChangesAsync();

            return new OperationResult { Success = true, Message = "Cập nhật thành công." };
        }
        private async Task<Employee?> GetEmployee(Guid id)
        {
            return await _context.Employees.Include(e => e.Dept)
                            .Include(e => e.User).ThenInclude(u => u.Roles)
                            .FirstOrDefaultAsync(e => e.EmpId == id);
        }
        private bool HasPermission(Employee emp)
        {
            return emp.User.Roles.Any(r => r.Name == "Admin" || r.Name == "Director");
        }
    }
}
