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
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", id));
            return department;
        }

        public async Task<List<Department>> ViewListDepartment(int choice = 0)
        {
            var list = _context.Departments.AsQueryable();

            if (choice == 1) // Active
            {
                list = list.Where(d => d.Status == "Active");
            }
            else if (choice == 2) // Inactive
            {
                list = list.Where(d => d.Status == "Inactive");
            }
            else if (choice == 0) // All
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

        public async Task AddNewDepartment(string name, string abbreviation, int? parentId)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(abbreviation))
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
                Abbreviation = abbreviation,
                Status = "Active",
                ParentId = parent?.DeptId
            };

            await _context.Departments.AddAsync(newDep);
            await _context.SaveChangesAsync();
        }

        public async Task AddEmployeeToDepartment(Guid empId, int depId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(empId));
                if (emp == null)
                    throw new Exception(MessageProvider.GetContent("MSG14"));
                if (emp.DeptId != null)
                    throw new Exception(MessageProvider.GetContent("MSG15", empId));
                var dept = await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == depId);
                if (dept == null)
                    throw new Exception(MessageProvider.GetContent("MSG13", depId));
                //Generate new EmpNo               
                string numericPart = emp.EmpNo.Substring(emp.EmpNo.Length - 8);
                string newEmpNo = $"NV{dept.Abbreviation.ToUpper()}{numericPart}";

                emp.EmpNo = newEmpNo;
                emp.DeptId = depId;
                emp.Position = "Employee";

                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == emp.UserId);
                if (user == null)
                    throw new Exception(MessageProvider.GetContent("MSG06", emp.UserId));

                user.Username = newEmpNo;
                user.Email = $"{newEmpNo}@gmail.com";

                _context.Users.Update(user);
                _context.Update(emp);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }

        public async Task TransferEmployeeToDepartment(int empId, int newDepId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId.Equals(empId));
                if (emp == null)
                    throw new Exception(MessageProvider.GetContent("MSG14"));
                var newDept = await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == newDepId);
                if (newDept == null)
                    throw new Exception(MessageProvider.GetContent("MSG13", newDepId));
                //Generate new EmpNo               
                string numericPart = emp.EmpNo.Substring(emp.EmpNo.Length - 8);
                string newEmpNo = $"NV{newDept.Abbreviation.ToUpper()}{numericPart}";

                emp.EmpNo = newEmpNo;
                emp.DeptId = newDepId;
                emp.Position = "Employee";

                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId.Equals(emp.EmpId));
                if (user == null) throw new Exception(MessageProvider.GetContent("MSG06", emp.UserId));

                user.Username = newEmpNo;
                user.Email = $"{newEmpNo}@gmail.com";
                _context.Users.Update(user);
                _context.Employees.Update(emp);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                throw new Exception(ex.Message);
            }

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
        public async Task UpdateDepartment(string? name, string? abbreviation, int? parentId, int deptId, Guid? headEmpId)
        {

            bool hasChange = false;
            var department = await _context.Departments.FindAsync(deptId);
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", deptId));
            if (!string.IsNullOrEmpty(name) && name != department.Name)
            {
                department.Name = name;
                hasChange = true;
            }
            if (!string.IsNullOrEmpty(abbreviation) && abbreviation != department.Abbreviation)
            {
                department.Abbreviation = abbreviation;
                hasChange = true;
            }
            if (parentId.HasValue)
            {
                if (parentId > 0 && parentId != department.ParentId)
                {
                    var parent = await _context.Departments.FindAsync(parentId);
                    if (parent == null)
                        throw new Exception(MessageProvider.GetContent("MSG11"));
                    department.ParentId = parent.DeptId;
                    hasChange = true;
                }
                else
                {
                    department.ParentId = null;
                }
            }
            // Cập nhật trưởng phòng
            if (headEmpId.HasValue && headEmpId != department.HeadEmpId)
            {
                department.HeadEmpId = headEmpId;
                hasChange = true;
            }
            if (!hasChange) return;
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
            if (sourceDept.HeadEmpId != null)
            {
                var headEmp = await _context.Employees.FindAsync(sourceDept.HeadEmpId);
                if (headEmp != null)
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
