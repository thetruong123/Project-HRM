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
        private readonly Guid adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        public EmployeeSummaryWorkUnitsRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> CreateSummary(Guid managerId, int month, int? inputYear = null)
        {
            if (month < 1 || month > 12) return new OperationResult { Success = false, Message = "Month invalid" };
            int year = inputYear ?? DateTime.Now.Year;

            List<Employee> deptEmpList;
            if (managerId == adminId)
                deptEmpList = await _context.Employees.ToListAsync(); // Admin xem tất cả
            else
            {
                var manager = await _context.Employees.Include(e => e.Dept)
                    .FirstOrDefaultAsync(e => e.EmpId == managerId);
                if (manager == null) return new OperationResult { Success = false, Message = "Manager not found" };
                deptEmpList = await _context.Employees.Where(e => e.DeptId == manager.DeptId).ToListAsync();
            }

            var empIds = deptEmpList.Select(e => e.EmpId).ToList();
            var attendances = await _context.Attendances
                .Where(a => empIds.Contains(a.EmpId.Value)
                         && a.AttDate.HasValue
                         && a.AttDate.Value.Month == month
                         && a.AttDate.Value.Year == year)
                .ToListAsync();

            foreach (var emp in deptEmpList)
            {
                float totalWU = attendances.Where(a => a.EmpId == emp.EmpId).Sum(a => a.WorkDayEquivalent ?? 0);
                var summary = await _context.EmployeeSummaryWorkUnits
                    .FirstOrDefaultAsync(s => s.EmpId == emp.EmpId && s.Year == year && s.Month == month);
                if (summary != null)
                {
                    if (summary.isLocked) continue;
                    summary.TotalWorkUnits = totalWU;
                    summary.DeptId = emp.DeptId.Value;
                    summary.AcceptedByManager = false;
                    summary.AcceptedByDirector = false;
                    _context.EmployeeSummaryWorkUnits.Update(summary);
                }
                else
                {
                    var raw = new EmployeeSummaryWorkUnit
                    {
                        EmpId = emp.EmpId,
                        DeptId = emp.DeptId ?? null,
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
        public async Task<GetAllSummaryResponseDto> GetAllSummary(Guid managerId, int? month, int? inputYear = null)
        {
            if (month < 1 || month > 12) throw new Exception(MessageProvider.GetContent(""));
            int year = inputYear ?? DateTime.Now.Year;

            var manager = await GetEmployee(managerId);
            if (manager == null)
                throw new Exception("Không tìm thấy nhân viên.");
            bool isAdmin = manager.User.Roles.Any(r => r.Name == "Admin");

            var query = _context.EmployeeSummaryWorkUnits.Where(s => s.Year == year).AsQueryable();
            if (!isAdmin)
            {
                query = query.Where(s => s.DeptId == manager.DeptId);
            }

            if (month != null)
            {
                if (1 <= month && month <= 12)
                {
                    query = query.Where(s => s.Month == month.Value);
                }
                else
                {
                    throw new Exception(MessageProvider.GetContent(""));
                }
            }

            var summaries = await query.Include(s => s.Emp)
                                            .ThenInclude(e => e.Dept)
                                        .Include(s => s.CheckedBy)
                                        .ToListAsync();
            var dtoList = summaries.Select(s => new EmployeeSummaryDto
            {
                Id = s.Id,
                EmpId = s.EmpId,
                EmpFullName = $"{s.Emp.FirstName} {s.Emp.LastName}",
                DeptId = s.Emp.DeptId ?? 0,
                DeptName = s.Emp.Dept?.Name,
                DeptAbbreviation = s.Emp.Dept?.Abbreviation,
                Year = s.Year,
                Month = s.Month,
                TotalWorkUnits = s.TotalWorkUnits,
                AcceptedByManagerName = s.CheckedBy != null ? $"{s.CheckedBy.FirstName} {s.CheckedBy.LastName}" : null,
                AcceptedByManager = s.AcceptedByManager,
                AcceptedByDirector = s.AcceptedByDirector,
                IsLocked = s.isLocked
            }).ToList();

            return new GetAllSummaryResponseDto
            {
                IsAdmin = isAdmin,
                DeptId = manager.DeptId,
                DeptName = manager.Dept?.Name,
                Summaries = dtoList
            };

        }
        public async Task<OperationResult> ApproveEmpSummary(Guid managerId, int summaryId, bool isApprove)
        {
            if (managerId != adminId)
            {
                var manager = await GetEmployee(managerId);
                if (manager == null)
                {
                    throw new Exception(MessageProvider.GetContent(""));
                }
                var summary1 = await _context.EmployeeSummaryWorkUnits
                                .FirstOrDefaultAsync(s => s.Id == summaryId
                                        && s.DeptId == manager.DeptId.Value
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
                summary1.AcceptedByManager = isApprove;
                summary1.CheckedById = manager.EmpId;
                await _context.SaveChangesAsync();
                return new OperationResult()
                {
                    Success = true,
                    Message = ""
                };
            }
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

            var query = _context.EmployeeSummaryWorkUnits.Where(s => s.Year == year && s.Month == month && s.AcceptedByManager);

            var managerDeptId = manager?.DeptId;
            if (managerId == adminId)
            {
                return new OperationResult { Success = false, Message = "" };
            }
            if (managerDeptId == null) return new OperationResult { Success = false, Message = "" };
            query = query.Where(s => s.DeptId == managerDeptId);

            float totalWU = await query.SumAsync(s => s.TotalWorkUnits);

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
