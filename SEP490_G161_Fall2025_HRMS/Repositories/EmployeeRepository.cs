using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly HrmContext _context;
        public EmployeeRepository(HrmContext context)
        {
            _context = context;
        }
        // Add methods for CRUD operations here
        public Employee? GetEmployeeById(int EmpId)
        {
            return _context.Employees.FirstOrDefault(e => e.EmpId == EmpId);
        }
    }
}
