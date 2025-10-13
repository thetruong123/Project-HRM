using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Helpers;
using Microsoft.EntityFrameworkCore;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly HrmContext _context;
        public DepartmentRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<Department?> GetDepartmentById(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if(department == null)
                throw new Exception(MessageProvider.GetContent("MSG13",id));
            return department;
        }

        public async Task<List<Department>> ViewListDepartment()
            {
            var list = await _context.Departments.ToListAsync();
            if (list == null || !list.Any())
                throw new Exception(MessageProvider.GetContent("MSG13"));
            return list;
        }

        public async Task AddNewDepartment(string name, int? parentId)
        {
            if (string.IsNullOrEmpty(name))
                throw new Exception(MessageProvider.GetContent("MSG10"));

            Department? parent = null;
            if (parentId > 0)
            {
                parent = await _context.Departments.FindAsync(parentId);
                if (parent == null)
                    throw new Exception(MessageProvider.GetContent("MSG11"));
            }

            var newDep = new Department
            {
                Name = name,
                ParentId = parent?.DeptId
            };

            await _context.Departments.AddAsync(newDep);
            await _context.SaveChangesAsync();
        }

        public async Task AddEmployeeToDepartment(int empId, int depId)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (emp == null)
                throw new Exception(MessageProvider.GetContent("MSG14"));
            if (emp.DeptId != null)
                throw new Exception(MessageProvider.GetContent("MSG15", empId));

            emp.DeptId = depId;
            _context.Update(emp);
            await _context.SaveChangesAsync();
        }

        public async Task TransferEmployeeToDepartment(int empId, int newDepId)
        {
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (emp == null)
                throw new Exception(MessageProvider.GetContent("MSG14"));

            emp.DeptId = newDepId;
            _context.Update(emp);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Employee>> GetEmployeesByDepartmentId(int depId)
        {
            var employees = await _context.Employees
                .Where(e => e.DeptId == depId)
                .ToListAsync();
            if (employees == null || !employees.Any())
                throw new Exception(MessageProvider.GetContent("MSG20", depId));
            return employees;
        }
        public async Task<Department?> UpdateDepartment(string name,int? parentId, int deptId)
        {
            var department = await _context.Departments.FindAsync(deptId);
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", deptId));
            if (!string.IsNullOrEmpty(name))
                department.Name = name;
            if (parentId.HasValue)
            {
                if (parentId > 0)
                {
                    var parent = await _context.Departments.FindAsync(parentId);
                    if (parent == null)
                        throw new Exception(MessageProvider.GetContent("MSG11"));
                    department.ParentId = parent.DeptId;
                }
                else
                {
                    department.ParentId = null;
                }
            }
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
            return department;
        }

    }
}
