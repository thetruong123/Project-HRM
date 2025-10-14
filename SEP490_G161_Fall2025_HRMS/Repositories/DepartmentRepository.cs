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

        public async Task<List<Department>> ViewListDepartment(int choice = 0)
            {
            var list =  _context.Departments.AsQueryable();

            if (choice == 1) // Active
            {
                list = list.Where(d => d.Status == "Active");
            }
            else if (choice == 2) // Inactive
            {
                list = list.Where(d => d.Status == "Inactive");
            }else if(choice == 0) // All
            {
                // No additional filtering needed
            }
            else
            {
                throw new Exception(MessageProvider.GetContent("MSG23"));
            }

            if (list == null || !list.Any())
                throw new Exception(MessageProvider.GetContent("MSG13"));
            return await list.ToListAsync();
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
                Status = "Active",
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
        public async Task UpdateDepartment(string? name,int? parentId, int deptId)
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
        }
        public async Task ForceDeleteDepartment(int deptId)
        {
            var department = await _context.Departments.FindAsync(deptId);
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", deptId));
            var employees = await _context.Employees.Where(e => e.DeptId == deptId).ToListAsync();
            if (employees.Any())
                throw new Exception(MessageProvider.GetContent("MSG21", deptId));
            var childDepartments = await _context.Departments.Where(d => d.ParentId == deptId).ToListAsync();
            if (childDepartments.Any())
                throw new Exception(MessageProvider.GetContent("MSG22", deptId));
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
        }
        public async Task DisableDepartment(int deptId)
        {
            var department = await _context.Departments.FindAsync(deptId);
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", deptId));
            var employees = await _context.Employees.Where(e => e.DeptId == deptId).ToListAsync();
            if (employees.Any())
                throw new Exception(MessageProvider.GetContent("MSG21", deptId));
            var childDepartments = await _context.Departments.Where(d => d.ParentId == deptId).ToListAsync();
            if (childDepartments.Any())
                throw new Exception(MessageProvider.GetContent("MSG22", deptId));
            department.Status = "Inactive";
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }
        public async Task EnableDepartment(int deptId)
        {
            var department = await _context.Departments.FindAsync(deptId);
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", deptId));
            department.Status = "Active";
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }
        public async Task Mergedepartments(int sourceDeptId, int targetDeptId)
        {
            if (sourceDeptId == targetDeptId)
                throw new Exception(MessageProvider.GetContent("MSG24"));
            var sourceDept = await _context.Departments.FindAsync(sourceDeptId);
            if (sourceDept == null)
                throw new Exception(MessageProvider.GetContent("MSG13", sourceDeptId));
            var targetDept = await _context.Departments.FindAsync(targetDeptId);
            if (targetDept == null)
                throw new Exception(MessageProvider.GetContent("MSG13", targetDeptId));
            //Transfer employees to target department
            var employeesToTransfer = await _context.Employees
                .Where(e => e.DeptId == sourceDeptId)
                .ToListAsync();
            foreach (var emp in employeesToTransfer)
            {
                emp.DeptId = targetDeptId;
                _context.Employees.Update(emp);
            }
            //Transfer child departments to target department
            var childDepartments = await _context.Departments
                .Where(d => d.ParentId == sourceDeptId)
                .ToListAsync();
            foreach (var child in childDepartments)
            {
                child.ParentId = targetDeptId;
                _context.Departments.Update(child);
            }
            // If source department has a head, demote them to regular employee
            if (sourceDept.HeadEmpId != null )
            {
                var headEmp = await _context.Employees.FindAsync(sourceDept.HeadEmpId);
                if(headEmp != null)
                {
                    headEmp.Position = "Employee";
                    _context.Employees.Update(headEmp);
                }
            }
            _context.Departments.Remove(sourceDept);
            await _context.SaveChangesAsync();
        }

    }
}
