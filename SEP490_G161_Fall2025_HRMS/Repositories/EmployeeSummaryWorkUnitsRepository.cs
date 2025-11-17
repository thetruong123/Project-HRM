using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeSummaryWorkUnitsRepository : IEmployeeSummaryWorkUnitsRepository
    {
        private readonly HrmContext _context;

        public EmployeeSummaryWorkUnitsRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> CreateSummary(Guid managerId, int month, int? inputYear = null)
        {
            int year = inputYear ?? DateTime.Now.Year;
            var manager = await _context.Employees.Include(e => e.Dept)
                            .FirstOrDefaultAsync(e => e.EmpId == managerId);
            if (manager == null)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }
            if (month < 0 || month > 12)
            {
                return new OperationResult()
                {
                    Success = false,
                    Message = ""
                };
            }
            var deptEmpList = await _context.Employees.Where(e => e.DeptId == manager.DeptId).ToListAsync();

            foreach (var emp in deptEmpList)
            {
                var attendances = await _context.Attendances
                    .Where(a => a.EmpId == emp.EmpId
                             && a.AttDate.HasValue
                             && a.AttDate.Value.Month == month
                             && a.AttDate.Value.Year == year)
                    .ToListAsync();

                float totalWU = attendances.Sum(a => a.WorkDayEquivalent ?? 0);

                var summary = await _context.EmployeeSummaryWorkUnits
                    .FirstOrDefaultAsync(s => s.EmpId == emp.EmpId && s.Year == year && s.Month == month);

                if (summary != null)
                {
                    if (summary.isLocked == true)
                    {
                        continue;
                    }
                    summary.TotalWorkUnits = totalWU;
                    summary.DeptId = manager.DeptId.Value;
                    summary.AcceptedByManager = false;
                    summary.AcceptedByDirector = false;
                    _context.EmployeeSummaryWorkUnits.Update(summary);
                }
                else
                {
                    _context.EmployeeSummaryWorkUnits.Add(new EmployeeSummaryWorkUnit
                    {
                        EmpId = emp.EmpId,
                        DeptId = manager.DeptId.Value,  
                        Year = year,
                        Month = month,
                        TotalWorkUnits = totalWU
                    });
                }
            }
            await _context.SaveChangesAsync(); // Save 1 lần

            return new OperationResult()
            {
                Success = true,
                Message = ""
            };

        }
        public async Task<List<EmployeeSummaryWorkUnit>> GetAllSummary(Guid managerId, int? month, int? inputYear =null)
        {
            int year = inputYear ?? DateTime.Now.Year;
            var manager = await _context.Employees.Include(e => e.Dept)
                            .FirstOrDefaultAsync(e => e.EmpId == managerId);
            if (manager == null)
            {
                throw new Exception(MessageProvider.GetContent(""));
            }

            if (month < 0 || month > 12)
            {
                throw new Exception(MessageProvider.GetContent(""));
            }
            var query = _context.EmployeeSummaryWorkUnits
            .Where(s => s.DeptId == manager.DeptId && s.Year == year);

            if (month != null)
                query = query.Where(s => s.Month == month.Value);

            var summaries = await query.ToListAsync();
            return summaries;

        }
        public async Task<OperationResult> ApproveEmpSummary(Guid managerId, int summaryId,bool isApprove)
        {
            var manager = await _context.Employees.Include(e => e.Dept)
                            .FirstOrDefaultAsync(e => e.EmpId == managerId);
            if (manager == null)
            {
                throw new Exception(MessageProvider.GetContent(""));
            }
            var summary = await _context.EmployeeSummaryWorkUnits
                            .FirstOrDefaultAsync(s => s.Id == summaryId
                                    && s.DeptId == manager.DeptId.Value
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
            int year = inputYear ?? DateTime.Now.Year;
            var manager = await _context.Employees.Include(e => e.Dept)
                            .FirstOrDefaultAsync(e => e.EmpId == managerId);
            if (manager == null)
            {
                return new OperationResult
                {
                    Success = false,
                    Message = ""
                };
            }
            var summary = _context.EmployeeSummaryWorkUnits
                                .Where(s => s.DeptId == manager.DeptId
                                && s.Year == year
                                && s.Month == month
                                && s.AcceptedByManager==true);
            float TotalWU = await summary.SumAsync(s => s.TotalWorkUnits);

            var deptSummary = await _context.DepartmentSummaryWorkUnits
                                    .FirstOrDefaultAsync(d => d.Month == month
                                    && d.Year == year
                                    && d.DeptId == manager.DeptId);
            if(deptSummary != null)
            {
                deptSummary.TotalWorkUnits = TotalWU;
                deptSummary.AcceptedByDirector = false;
                _context.DepartmentSummaryWorkUnits.Update(deptSummary);
            }
            else
            {
                _context.DepartmentSummaryWorkUnits.Add(new DepartmentSummaryWorkUnit
                {
                    DeptId = manager.DeptId.Value,
                    Month = month,
                    Year = year,
                    TotalWorkUnits = TotalWU,
                    AcceptedByDirector = false
                });
            }
            await _context.SaveChangesAsync();
            return new OperationResult
            {
                Success = true,
                Message = ""
            };
        }
    }
}
