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

        public async Task<OperationResult> CreateSummary(Guid empId, int month, int? inputYear = null)
        {
            if (month < 1 || month > 12) return new OperationResult { Success = false, Message = "" };
            int year = inputYear ?? DateTime.Now.Year;

            var emp = await GetEmployee(empId);
            if (emp == null)
                return new OperationResult { Success = false, Message = "" };
            var isAdmin = emp.User.Roles.Any(r => r.Name == "Admin");
            var isManager = emp.User.Roles.Any(r => r.Name == "Manager");
            List<Employee> deptEmpList;

            if (isAdmin)
                deptEmpList = await _context.Employees.ToListAsync(); // Admin xem tất cả
            else if (isManager)
            {
                deptEmpList = await _context.Employees.Where(e => e.DeptId == emp.DeptId).ToListAsync();
            }
            else
            {
                return new OperationResult { Success = false, Message = "" };
            }

            var empIds = deptEmpList.Select(e => e.EmpId).ToList();
            var attendances = await _context.Attendances
                .Where(a => empIds.Contains(a.EmpId.Value)
                         && a.AttDate.HasValue
                         && a.AttDate.Value.Month == month
                         && a.AttDate.Value.Year == year)
                .ToListAsync();

            foreach (var item in deptEmpList)
            {
                float totalWU = attendances.Where(a => a.EmpId == item.EmpId).Sum(a => a.WorkDayEquivalent ?? 0);
                var summary = await _context.EmployeeSummaryWorkUnits
                    .FirstOrDefaultAsync(s => s.EmpId == item.EmpId && s.Year == year && s.Month == month);
                if (summary != null)
                {
                    if (summary.isLocked || summary.isSubmitted) continue;
                    summary.TotalWorkUnits = totalWU;
                    summary.DeptId = item.DeptId.Value;
                    summary.AcceptedByManager = false;
                    summary.AcceptedByDirector = false;
                    _context.EmployeeSummaryWorkUnits.Update(summary);
                }
                else
                {
                    var raw = new EmployeeSummaryWorkUnit
                    {
                        EmpId = item.EmpId,
                        DeptId = item.DeptId ?? null,
                        Year = year,
                        Month = month,
                        TotalWorkUnits = totalWU
                    };
                    _context.EmployeeSummaryWorkUnits.Add(raw);
                }
            }

            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "" };
        }
        public async Task<GetAllSummaryResponseDto> GetAllSummary(Guid managerId, GetSummaryRequestDto request)
        {
            // 1. Validate tháng năm
            if (request.Month.HasValue && (request.Month < 1 || request.Month > 12))
                throw new Exception(MessageProvider.GetContent("Tháng không hợp lệ"));

            int year = request.Year ?? DateTime.Now.Year;

            // 2. Lấy thông tin Manager/User
            var manager = await GetEmployee(managerId);
            if (manager == null) throw new Exception("Không tìm thấy nhân viên.");

            bool isAdmin = manager.User.Roles.Any(r => r.Name == "Admin");
            bool isManager = manager.User.Roles.Any(r => r.Name == "Manager");

            // 3. Bắt đầu Query (Chưa execute SQL)
            var query = _context.EmployeeSummaryWorkUnits.AsNoTracking() // Tối ưu hiệu năng đọc
                                .Where(s => s.Year == year);

            // -- Quyền hạn --
            if (!isAdmin)
            {
                if (!isManager) throw new Exception(MessageProvider.GetContent("Access Denied"));
                query = query.Where(s => s.DeptId == manager.DeptId);
            }

            // -- Filter: Tháng --
            if (request.Month.HasValue)
            {
                query = query.Where(s => s.Month == request.Month.Value);
            }

            // -- Filter: Tìm theo Mã nhân viên (EmpNo) --
            if (!string.IsNullOrEmpty(request.KeywordEmpNo))
            {
                query = query.Where(s => s.Emp.EmpNo.Contains(request.KeywordEmpNo));
            }

            // -- Filter: Tìm theo Tên nhân viên --
            if (!string.IsNullOrEmpty(request.KeywordName))
            {
                // Tìm gần đúng trong FirstName hoặc LastName
                // Lưu ý: Tùy database collation mà có thể cần xử lý chữ hoa/thường
                query = query.Where(s => s.Emp.FirstName.Contains(request.KeywordName)
                                      || s.Emp.LastName.Contains(request.KeywordName));
            }

            // 4. Đếm tổng số bản ghi (Để tính tổng số trang)
            var totalRecords = await query.CountAsync();

            // 5. Query lấy dữ liệu & Phân trang
            // Lưu ý: Cần OrderBy trước khi Skip/Take
            var dtoList = await query
                .OrderByDescending(s => s.Month) // Sắp xếp, ví dụ theo tháng hoặc EmpNo
                .ThenBy(s => s.Emp.EmpNo)
                .Skip((request.PageIndex - 1) * request.PageSize) // Bỏ qua trang trước
                .Take(request.PageSize)                           // Lấy số lượng cần
                .Select(s => new EmployeeSummaryDto // Map trực tiếp để tối ưu SQL
                {
                    Id = s.Id,
                    EmpId = s.EmpId,
                    EmpNo = s.Emp.EmpNo,
                    EmpFullName = s.Emp.FirstName + " " + s.Emp.LastName, // Concatenation
                    DeptId = s.Emp.DeptId ?? 0,
                    DeptName = s.Emp.Dept != null ? s.Emp.Dept.Name : null,
                    DeptAbbreviation = s.Emp.Dept != null ? s.Emp.Dept.Abbreviation : null,
                    Year = s.Year,
                    Month = s.Month,
                    TotalWorkUnits = s.TotalWorkUnits,
                    AcceptedByManagerName = s.CheckedBy != null ? s.CheckedBy.FirstName + " " + s.CheckedBy.LastName : null,
                    AcceptedByManager = s.AcceptedByManager,
                    AcceptedByDirector = s.AcceptedByDirector,
                    IsLocked = s.isLocked,
                    IsSubmitted = s.isSubmitted
                })
                .ToListAsync();

            // 6. Trả về kết quả
            return new GetAllSummaryResponseDto
            {
                IsAdmin = isAdmin,
                DeptId = manager.DeptId,
                DeptName = manager.Dept?.Name,

                // Metadata phân trang
                TotalRecords = totalRecords,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,

                Summaries = dtoList
            };
        }
        public async Task<OperationResult> ApproveEmpSummary(Guid empId, int summaryId, bool isApprove)
        {
            var emp = await GetEmployee(empId);
            if (emp == null)
            {
                throw new Exception(MessageProvider.GetContent(""));
            }
            var isAdmin = emp.User.Roles.Select(r => r.Name).Contains("Admin");
            var isManager = emp.User.Roles.Select(r => r.Name).Contains("Manager");
            // Manager không thể approve/unapprove nếu summary đã được gửi (isSubmitted) hoặc đã lock
            if (!isAdmin)
            {
                if(!isManager)
                {
                    return new OperationResult()
                    {
                        Success = false,
                        Message = ""
                    };
                }
                var summary1 = await _context.EmployeeSummaryWorkUnits
                                .FirstOrDefaultAsync(s => s.Id == summaryId
                                        && s.DeptId == emp.DeptId.Value
                                        && s.isLocked == false
                                    );
                if (summary1 == null)
                {
                    return new OperationResult()
                    {
                        Success = false,
                        Message = ""
                    };
                }

                if (summary1.isSubmitted)
                {
                    return new OperationResult()
                    {
                        Success = false,
                        Message = ""
                    };
                }

                summary1.AcceptedByManager = isApprove;
                summary1.CheckedById = emp.EmpId;
                await _context.SaveChangesAsync();
                return new OperationResult()
                {
                    Success = true,
                    Message = ""
                };
            }

            // Admin path: vẫn không cho thay đổi nếu isLocked hoặc isSubmitted
            var summary = await _context.EmployeeSummaryWorkUnits
                            .FirstOrDefaultAsync(s => s.Id == summaryId
                                    && s.isLocked == false
                                );
            if (summary == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }
            if (summary.isSubmitted)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }
            summary.AcceptedByManager = isApprove;
            await _context.SaveChangesAsync();
            return new OperationResult()
            {
                Success = true,
                Message = ""
            };
        }
        public async Task<OperationResult> SendSummaryToDirector(Guid managerId, int month, int? inputYear = null)
        {
            if (month < 1 || month > 12) return new OperationResult { Success = false, Message = "" };
            int year = inputYear ?? DateTime.Now.Year;

            var manager = await GetEmployee(managerId);
            //Manager mới đc gửi
            if (!manager.User.Roles.Select(r => r.Name).Contains("Manager"))
            {
                return new OperationResult { Success = false, Message = "" };
            }
            //Manager k có phòng ban?????
            var managerDeptId = manager?.DeptId;
            if (managerDeptId == null) return new OperationResult { Success = false, Message = "" };
            //Lấy tất cả bản ghi đã đc approve trong phòng ban
            var toSend = await _context.EmployeeSummaryWorkUnits
                    .Where(s => s.Year == year
                             && s.Month == month
                             && s.DeptId == managerDeptId
                             && s.AcceptedByManager)
                    .ToListAsync();

            var empInDept = await _context.EmployeeSummaryWorkUnits
                    .Where(s => s.Year == year
                             && s.Month == month
                             && s.DeptId == managerDeptId)
                    .ToListAsync();
            //Reset trạng thái cho tất cả Emp trừ những bản ghi đã lock
            foreach (var item in empInDept)
            {
                if (item.isLocked) continue;
                item.isSubmitted = false;
                _context.EmployeeSummaryWorkUnits.Update(item);
            }
            //Chỉ những bản ghi được approve mới đc gửi
            foreach (var item in toSend)
            {
                item.isSubmitted = true;
                _context.EmployeeSummaryWorkUnits.Update(item);
            }
            //Tổng công của phòng ban đã được gửi
            float totalWU = toSend.Sum(s => s.TotalWorkUnits);
            var deptSummary = await _context.DepartmentSummaryWorkUnits
                                                .FirstOrDefaultAsync(d => d.Month == month && d.Year == year && d.DeptId == manager.DeptId);
            if (deptSummary != null)
            {
                deptSummary.TotalWorkUnits = totalWU;
                deptSummary.AcceptedByDirector = false;
                _context.DepartmentSummaryWorkUnits.Update(deptSummary);
            }
            else
            {
                var raw = new DepartmentSummaryWorkUnit
                {
                    DeptId = manager.DeptId.Value,
                    Month = month,
                    Year = year,
                    TotalWorkUnits = totalWU,
                    AcceptedByDirector = false
                };
                _context.DepartmentSummaryWorkUnits.Add(raw);
            }
            await _context.SaveChangesAsync();
            return new OperationResult { Success = true, Message = "" };
        }
        private async Task<Employee?> GetEmployee(Guid id)
        {
            return await _context.Employees.Include(e => e.Dept)
                            .Include(e => e.User).ThenInclude(u => u.Roles)
                            .FirstOrDefaultAsync(e => e.EmpId == id);
        }
    }
}
