using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeSummaryWorkUnitsRepository : IEmployeeSummaryWorkUnitsRepository
    {
        private readonly HrmContext _context;
        public EmployeeSummaryWorkUnitsRepository(HrmContext context)
        {
            _context = context;
        }

        // =================================================================================
        // 1. CREATE SUMMARY
        // Logic: Tạo/Reset bảng tổng hợp -> "Draft". Tính toán lại công từ Matrix.
        // =================================================================================
        public async Task<OperationResult> CreateSummary(Guid empId, int month, int? inputYear = null)
        {
            if (month < 1 || month > 12) return new OperationResult { Success = false, Message = "Tháng không hợp lệ" };
            int year = inputYear ?? DateTime.Now.Year;

            var manager = await GetEmployee(empId);
            if (manager == null || !manager.DeptId.HasValue)
                return new OperationResult { Success = false, Message = "Bạn không thuộc phòng ban nào." };

            // 1. Kiểm tra bảng tổng hợp phòng ban hiện tại
            var deptSummary = await _context.DepartmentSummaryWorkUnits
                .FirstOrDefaultAsync(d => d.DeptId == manager.DeptId && d.Month == month && d.Year == year);

            // NẾU ĐÃ KHÓA HOẶC ĐÃ DUYỆT -> CHẶN
            if (deptSummary != null && (deptSummary.IsLocked || deptSummary.Status == "Approved"))
            {
                return new OperationResult { Success = false, Message = "Bảng công đã được Duyệt hoặc Khóa. Không thể tạo lại." };
            }

            // 2. Upsert DeptSummary (Đưa về trạng thái DRAFT)
            if (deptSummary == null)
            {
                deptSummary = new DepartmentSummaryWorkUnit
                {
                    DeptId = manager.DeptId.Value,
                    Month = month,
                    Year = year,
                    Status = "Draft", // <--- Quan trọng
                    TotalWorkUnits = 0,
                    AcceptedByDirector = false,
                    IsLocked = false
                };
                _context.DepartmentSummaryWorkUnits.Add(deptSummary);
            }
            else
            {
                // Nếu đang là Submitted hoặc Rejected -> Reset về Draft để làm lại
                deptSummary.Status = "Draft";
                deptSummary.AcceptedByDirector = false;
                _context.DepartmentSummaryWorkUnits.Update(deptSummary);
            }

            // 3. Tính toán dữ liệu nhân viên (Lấy từ Attendance Matrix)
            var employees = await _context.Employees
                .Where(e => e.DeptId == manager.DeptId)
                .ToListAsync();
            var empIds = employees.Select(e => e.EmpId).ToList();

            var attendances = await _context.Attendances
                .Where(a => empIds.Contains(a.EmpId.Value)
                         && a.AttDate.HasValue
                         && a.AttDate.Value.Month == month
                         && a.AttDate.Value.Year == year)
                .ToListAsync();

            foreach (var emp in employees)
            {
                float totalWU = attendances
                    .Where(a => a.EmpId == emp.EmpId)
                    .Sum(a => a.WorkDayEquivalent ?? 0);

                var empSum = await _context.EmployeeSummaryWorkUnits
                    .FirstOrDefaultAsync(s => s.EmpId == emp.EmpId && s.Year == year && s.Month == month);

                if (empSum != null)
                {
                    // Update
                    empSum.TotalWorkUnits = totalWU;
                    empSum.AcceptedByManager = false; // Reset: Manager phải duyệt lại số mới
                    empSum.AcceptedByDirector = false;
                    empSum.isSubmitted = false;       // Reset cờ submit cá nhân
                    _context.EmployeeSummaryWorkUnits.Update(empSum);
                }
                else
                {
                    // Create
                    var newSum = new EmployeeSummaryWorkUnit
                    {
                        EmpId = emp.EmpId,
                        DeptId = manager.DeptId,
                        Year = year,
                        Month = month,
                        TotalWorkUnits = totalWU,
                        AcceptedByManager = false,
                        isSubmitted = false
                    };
                    _context.EmployeeSummaryWorkUnits.Add(newSum);
                }
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "Đã tổng hợp số liệu (Draft)." };
        }

        // =================================================================================
        // 2. SEND TO DIRECTOR
        // Logic: Validate tất cả đã Approve -> Chuyển Status Dept thành "Submitted"
        // =================================================================================
        public async Task<OperationResult> SendSummaryToDirector(Guid managerId, int month, int? inputYear = null)
        {
            if (month < 1 || month > 12) return new OperationResult { Success = false, Message = "Tháng không hợp lệ" };
            int year = inputYear ?? DateTime.Now.Year;

            var manager = await GetEmployee(managerId);
            if (manager == null || !manager.DeptId.HasValue)
                return new OperationResult { Success = false, Message = "Lỗi quyền hạn." };

            // 1. Validate: Có nhân viên nào chưa được Manager duyệt không?
            var unapprovedCount = await _context.EmployeeSummaryWorkUnits
                .CountAsync(s => s.DeptId == manager.DeptId
                              && s.Month == month
                              && s.Year == year
                              && !s.AcceptedByManager); // Check AcceptedByManager = false

            if (unapprovedCount > 0)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = $"Còn {unapprovedCount} nhân viên chưa được duyệt. Vui lòng Approve tất cả trước khi gửi."
                };
            }

            // 2. Lấy DeptSummary để cập nhật
            var deptSummary = await _context.DepartmentSummaryWorkUnits
                .FirstOrDefaultAsync(d => d.DeptId == manager.DeptId && d.Month == month && d.Year == year);

            if (deptSummary == null)
                return new OperationResult { Success = false, Message = "Chưa có bảng tổng hợp. Vui lòng bấm Create Summary trước." };

            // 3. Cập nhật Trạng thái "Submitted"
            deptSummary.Status = "Submitted";

            // Tính tổng công cả phòng để cập nhật luôn vào DeptSummary
            var totalDeptWU = await _context.EmployeeSummaryWorkUnits
                .Where(s => s.DeptId == manager.DeptId && s.Month == month && s.Year == year)
                .SumAsync(s => s.TotalWorkUnits);

            deptSummary.TotalWorkUnits = totalDeptWU;

            _context.DepartmentSummaryWorkUnits.Update(deptSummary);

            // 4. (Tùy chọn) Cập nhật cờ isSubmitted cho từng nhân viên (để UI cũ vẫn chạy đúng)
            var empSummaries = await _context.EmployeeSummaryWorkUnits
                .Where(s => s.DeptId == manager.DeptId && s.Month == month && s.Year == year)
                .ToListAsync();

            foreach (var item in empSummaries)
            {
                item.isSubmitted = true;
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "Đã gửi lên Giám đốc phê duyệt." };
        }

        // =================================================================================
        // 3. APPROVE EMP SUMMARY (Manager duyệt từng người)
        // =================================================================================
        public async Task<OperationResult> ApproveEmpSummary(Guid empId, int summaryId, bool isApprove)
        {
            var manager = await GetEmployee(empId);
            if (manager == null) return new OperationResult { Success = false, Message = "User not found" };

            var summary = await _context.EmployeeSummaryWorkUnits.FindAsync(summaryId);
            if (summary == null) return new OperationResult { Success = false, Message = "Not found" };

            // Check quyền: Phải cùng phòng (trừ Admin)
            bool isAdmin = manager.User.Roles.Any(r => r.Name == "Admin");
            if (!isAdmin && summary.DeptId != manager.DeptId)
                return new OperationResult { Success = false, Message = "Access Denied" };

            // CHẶN SỬA NẾU ĐÃ GỬI HOẶC KHÓA
            // Nếu Dept đã Submitted -> Manager không được sửa Reject/Approve nữa (phải chờ Director reject trả về)
            var deptSum = await _context.DepartmentSummaryWorkUnits
                .FirstOrDefaultAsync(d => d.DeptId == summary.DeptId && d.Month == summary.Month && d.Year == summary.Year);

            if (deptSum != null && (deptSum.Status == "Submitted" || deptSum.Status == "Approved" || deptSum.IsLocked))
            {
                return new OperationResult { Success = false, Message = "Bảng công đã Gửi hoặc Khóa. Không thể thay đổi trạng thái." };
            }

            summary.AcceptedByManager = isApprove;
            summary.CheckedById = manager.EmpId;

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "Cập nhật thành công." };
        }

        // =================================================================================
        // 4. GET ALL SUMMARY (Giữ nguyên logic query, chỉ đảm bảo logic hiển thị)
        // =================================================================================
        public async Task<GetAllSummaryResponseDto> GetAllSummary(Guid managerId, GetSummaryRequestDto request)
        {
            // (Giữ nguyên logic cũ của bạn, chỉ cần chú ý mapping)
            // Mình copy lại logic cũ và chuẩn hóa 1 chút
            int year = request.Year ?? DateTime.Now.Year;
            var manager = await GetEmployee(managerId);
            if (manager == null) throw new Exception("N/A");

            bool isAdmin = manager.User.Roles.Any(r => r.Name == "Admin");
            bool isManager = manager.User.Roles.Any(r => r.Name == "Manager");

            var query = _context.EmployeeSummaryWorkUnits.AsNoTracking().Where(s => s.Year == year);

            if (!isAdmin)
            {
                if (!isManager) throw new Exception("Access Denied");
                query = query.Where(s => s.DeptId == manager.DeptId);
            }
            if (request.Month.HasValue) query = query.Where(s => s.Month == request.Month.Value);
            if (!string.IsNullOrEmpty(request.KeywordEmpNo)) query = query.Where(s => s.Emp.EmpNo.Contains(request.KeywordEmpNo));
            if (!string.IsNullOrEmpty(request.KeywordName)) query = query.Where(s => s.Emp.FirstName.Contains(request.KeywordName) || s.Emp.LastName.Contains(request.KeywordName));

            var totalRecords = await query.CountAsync();
            var dtoList = await query
                .OrderByDescending(s => s.Month).ThenBy(s => s.Emp.EmpNo)
                .Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize)
                .Select(s => new EmployeeSummaryDto
                {
                    Id = s.Id,
                    EmpId = s.EmpId,
                    EmpNo = s.Emp.EmpNo,
                    EmpFullName = s.Emp.FirstName + " " + s.Emp.LastName,
                    DeptId = s.Emp.DeptId ?? 0,
                    DeptName = s.Emp.Dept != null ? s.Emp.Dept.Name : "",
                    Year = s.Year,
                    Month = s.Month,
                    TotalWorkUnits = s.TotalWorkUnits,
                    AcceptedByManagerName = s.CheckedBy != null ? s.CheckedBy.FirstName + " " + s.CheckedBy.LastName : "",
                    AcceptedByManager = s.AcceptedByManager,
                    AcceptedByDirector = s.AcceptedByDirector,
                    IsLocked = s.isLocked,
                    IsSubmitted = s.isSubmitted // Cái này map từ entity
                })
                .ToListAsync();

            return new GetAllSummaryResponseDto
            {
                IsAdmin = isAdmin,
                DeptId = manager.DeptId,
                TotalRecords = totalRecords,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Summaries = dtoList
            };
        }

        private async Task<Employee?> GetEmployee(Guid id)
        {
            return await _context.Employees.Include(e => e.Dept).Include(e => e.User).ThenInclude(u => u.Roles).FirstOrDefaultAsync(e => e.EmpId == id);
        }
    }
}
