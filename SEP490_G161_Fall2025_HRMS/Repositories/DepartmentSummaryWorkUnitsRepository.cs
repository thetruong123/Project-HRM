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
        public async Task<List<DepartmentSummaryWorkUnit>> GetAllSummary(Guid directorId, int? month, int? inputYear)
        {
            int year = inputYear ?? DateTime.Now.Year;
            var director = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == directorId);
            if (director == null & directorId != adminId)
            {
                throw new Exception(MessageProvider.GetContent(""));
            }

            var query = _context.DepartmentSummaryWorkUnits.Where(d => d.Year == year
                                    && d.Month == month);
            if (month != null)
            {
                if (0 <= month && month <= 12)
                {
                    query = query.Where(s => s.Month == month.Value);
                }
                else
                {
                    throw new Exception(MessageProvider.GetContent(""));
                }
            }
            var summary = await query.ToListAsync();

            return summary;
        }
        public async Task<OperationResult> ApproveDeptSummary(Guid directorId, int deptSummaryId,bool isApprove)
       {
            var director = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == directorId);
            if (director == null && directorId != adminId)
            {
                return new OperationResult { Success = false, Message = "" };
            }
            var deptSummary = await _context.DepartmentSummaryWorkUnits.FirstOrDefaultAsync(s => s.Id == deptSummaryId);
            if(deptSummary == null)
            {
                return new OperationResult { Success= false,Message="" };
            }
            deptSummary.AcceptedByDirector = isApprove;
            _context.DepartmentSummaryWorkUnits.Update(deptSummary);
            var empSummary = await _context.EmployeeSummaryWorkUnits.Where(e => e.DeptId == deptSummary.DeptId).ToListAsync();
            foreach (var emp in empSummary)
            {   
                emp.AcceptedByDirector = isApprove;
                emp.isLocked = true;
                _context.EmployeeSummaryWorkUnits.Update(emp);
            }
            return new OperationResult { Success = false, Message = "" };
        }
    }
}
