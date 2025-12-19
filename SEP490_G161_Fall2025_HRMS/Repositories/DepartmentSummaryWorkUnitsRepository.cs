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

        public DepartmentSummaryWorkUnitsRepository(HrmContext context)
        {
            _context = context;
        }

        // =========================================================================
        // 1. GET ALL SUMMARY (Cho Director xem danh sách các phòng)
        // =========================================================================
        public async Task<List<DeptSummaryDto>> GetAllSummary(Guid directorId, int? month, int? inputYear)
        {
            int year = inputYear ?? DateTime.Now.Year;

            // 1. Check quyền
            var director = await GetEmployee(directorId);
            if (director == null || !HasPermission(director))
                throw new Exception("Access Denied");

            // 2. Query
            var query = _context.DepartmentSummaryWorkUnits
                                .Include(d => d.Dept)
                                .Where(d => d.Year == year);

            if (month != null)
            {
                if (month < 1 || month > 12) throw new Exception("Invalid Month");
                query = query.Where(s => s.Month == month.Value);
            }

            var summary = await query.ToListAsync();

            // 3. Map sang DTO (Bổ sung Status)
            return summary.Select(item => new DeptSummaryDto
            {
                Id = item.Id,
                DeptId = item.DeptId,
                DeptName = item.Dept.Name,
                Abbreviation = item.Dept.Abbreviation,
                Year = item.Year,
                Month = item.Month,
                TotalWorkUnits = item.TotalWorkUnits,

                // Map các trường trạng thái mới
                Status = item.Status, // (Draft, Submitted, Approved, Rejected)
                AcceptedByDirector = item.AcceptedByDirector,
                IsLocked = item.IsLocked

            }).ToList();
        }

        // =========================================================================
        // 2. APPROVE / REJECT (Giám đốc duyệt/từ chối bảng công)
        // =========================================================================
        public async Task<OperationResult> ApproveDeptSummary(Guid directorId, int deptSummaryId, bool isApprove)
        {
            // 1. Check quyền
            var director = await GetEmployee(directorId);
            if (director == null || !HasPermission(director))
                return new OperationResult { Success = false, Message = "Không có quyền thực hiện." };

            // 2. Lấy bản ghi
            var deptSummary = await _context.DepartmentSummaryWorkUnits
                                            .FirstOrDefaultAsync(s => s.Id == deptSummaryId);

            if (deptSummary == null)
                return new OperationResult { Success = false, Message = "Không tìm thấy bảng tổng hợp." };

            // Logic check: Chỉ được duyệt khi trạng thái là Submitted (Đã gửi)
            // Nếu muốn Director có quyền duyệt lại cái đã Rejected thì bỏ check này đi tùy bạn
            if (deptSummary.Status != "Submitted" && deptSummary.Status != "Approved" && deptSummary.Status != "Rejected")
            {
                return new OperationResult { Success = false, Message = "Bảng công chưa được gửi lên (Draft)." };
            }

            // 3. Cập nhật trạng thái
            if (isApprove)
            {
                deptSummary.Status = "Approved";
                deptSummary.AcceptedByDirector = true;
            }
            else
            {
                deptSummary.Status = "Rejected"; // Trả về cho Manager sửa
                deptSummary.AcceptedByDirector = false;
                deptSummary.IsLocked = false; // Mở khóa nếu lỡ đang khóa
            }

            _context.DepartmentSummaryWorkUnits.Update(deptSummary);

            // 4. Cascade Update: Cập nhật luôn cho tất cả nhân viên bên trong
            var empSummaries = await _context.EmployeeSummaryWorkUnits
                                           .Where(e => e.DeptId == deptSummary.DeptId
                                                   && e.Year == deptSummary.Year
                                                   && e.Month == deptSummary.Month)
                                           .ToListAsync();

            foreach (var emp in empSummaries)
            {
                // Nếu Director duyệt -> Nhân viên cũng được tick là Director đã duyệt
                emp.AcceptedByDirector = isApprove;

                // Nếu Director từ chối -> Reset cờ Submitted của nhân viên (để UI Manager hiển thị lại trạng thái cần sửa)
                if (!isApprove)
                {
                    emp.isSubmitted = false;
                }

                _context.EmployeeSummaryWorkUnits.Update(emp);
            }

            await _context.SaveChangesAsync();

            string action = isApprove ? "Duyệt" : "Từ chối";
            return new OperationResult { Success = true, Message = $"Đã {action} bảng công thành công." };
        }

        // =========================================================================
        // 3. LOCK (Khóa cứng bảng lương để chuyển kế toán)
        // =========================================================================
        public async Task<OperationResult> LockDeptSummary(Guid directorId, int deptSummaryId, bool isLock)
        {
            // 1. Check quyền
            var director = await GetEmployee(directorId);
            if (director == null || !HasPermission(director))
                return new OperationResult { Success = false, Message = "Không có quyền." };

            var deptSummary = await _context.DepartmentSummaryWorkUnits
                                            .FirstOrDefaultAsync(s => s.Id == deptSummaryId);

            if (deptSummary == null)
                return new OperationResult { Success = false, Message = "Không tìm thấy." };

            // 2. Validate: Chỉ khóa được nếu ĐÃ DUYỆT (Approved)
            if (deptSummary.Status != "Approved")
            {
                return new OperationResult { Success = false, Message = "Bảng công chưa được Duyệt, không thể Khóa." };
            }

            // 3. Thực hiện khóa
            deptSummary.IsLocked = isLock;
            _context.DepartmentSummaryWorkUnits.Update(deptSummary);

            // Khóa luôn các bản ghi con
            var empSummaries = await _context.EmployeeSummaryWorkUnits
                                           .Where(e => e.DeptId == deptSummary.DeptId
                                                   && e.Year == deptSummary.Year
                                                   && e.Month == deptSummary.Month)
                                           .ToListAsync();

            foreach (var emp in empSummaries)
            {
                emp.isLocked = isLock;
                _context.EmployeeSummaryWorkUnits.Update(emp);
            }

            await _context.SaveChangesAsync();
            string action = isLock ? "Khóa" : "Mở khóa";
            return new OperationResult { Success = true, Message = $"Đã {action} bảng công thành công." };
        }

        // --- Private Helpers ---
        private async Task<Employee?> GetEmployee(Guid id)
        {
            return await _context.Employees.Include(e => e.Dept)
                            .Include(e => e.User).ThenInclude(u => u.Roles)
                            .FirstOrDefaultAsync(e => e.EmpId == id);
        }
        private bool HasPermission(Employee emp)
        {
            return emp.User.Roles.Any(r => r.Name == "Admin" || r.Name == "Director" || r.Name == "HR");
        }
    }
}
