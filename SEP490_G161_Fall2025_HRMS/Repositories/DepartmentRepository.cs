using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Linq;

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

                

                var dept = await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == depId);
                if (dept == null)
                    throw new Exception(MessageProvider.GetContent("MSG13", depId));

                // Gán phòng ban, vị trí và ManagerID
                emp.DeptId = depId;
                emp.Position = "Employee";
                emp.ManagerId = dept.HeadEmpId; // Lấy trưởng phòng từ bảng Department

                // Nếu muốn update user liên quan (nếu cần)
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == emp.UserId);
                if (user != null)
                {
                    // gán gì đó nếu cần
                    _context.Users.Update(user);
                }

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

        public async Task TransferEmployeeToDepartment(Guid empId, int newDepId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Lấy thông tin nhân viên
                var emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
                if (emp == null)
                    throw new Exception(MessageProvider.GetContent("MSG14"));

                // 2. Lấy phòng mới
                var newDept = await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == newDepId);
                if (newDept == null)
                    throw new Exception(MessageProvider.GetContent("MSG13", newDepId));

                // 3. Lấy phòng cũ
                var oldDeptId = emp.DeptId;
                var oldDept = oldDeptId != null
                    ? await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == oldDeptId)
                    : null;

                // 4. Xử lý nếu nhân viên là trưởng phòng cũ
                if (oldDept != null && oldDept.HeadEmpId == emp.EmpId)
                {
                    oldDept.HeadEmpId = null;

                    var employeesInOldDept = await _context.Employees
                        .Where(e => e.DeptId == oldDeptId && e.EmpId != emp.EmpId)
                        .ToListAsync();

                    foreach (var e in employeesInOldDept)
                        e.ManagerId = null;

                    _context.Departments.Update(oldDept);
                    _context.Employees.UpdateRange(employeesInOldDept);
                }

                // 5. Set ManagerId của nhân viên sang trưởng phòng mới (nếu có)
                emp.ManagerId = newDept.HeadEmpId;

                // 6. Update phòng và reset vị trí về "Employee"
                emp.DeptId = newDepId;
                emp.Position = "Employee";
                _context.Employees.Update(emp);

                // --- PHẦN MỚI: Cập nhật DeptId trong EmployeeSummaryWorkUnits ---
                // Lấy danh sách các bản ghi chấm công/tổng hợp công của nhân viên này
                var workUnits = await _context.EmployeeSummaryWorkUnits
                    .Where(w => w.EmpId == empId)
                    .ToListAsync();

                if (workUnits.Any())
                {
                    foreach (var item in workUnits)
                    {
                        // Logic quan trọng: Bạn có muốn cập nhật cả những phiếu ĐÃ KHÓA (isLocked) không?
                        // Nếu chỉ muốn cập nhật phiếu chưa khóa, hãy mở comment dòng if dưới đây:
                        // if (item.isLocked != true) 
                        {
                            item.DeptId = newDepId;
                        }
                    }
                    _context.EmployeeSummaryWorkUnits.UpdateRange(workUnits);
                }
                // ---------------------------------------------------------------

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
            var department = await _context.Departments.FindAsync(deptId);
            if (department == null)
                throw new Exception(MessageProvider.GetContent("MSG13", deptId));

            bool hasChange = false;

            // Cập nhật tên
            if (!string.IsNullOrEmpty(name) && name != department.Name)
            {
                department.Name = name;
                hasChange = true;
            }

            // Cập nhật viết tắt
            if (!string.IsNullOrEmpty(abbreviation) && abbreviation != department.Abbreviation)
            {
                department.Abbreviation = abbreviation;
                hasChange = true;
            }

            // Cập nhật phòng cha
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
                else if (parentId <= 0 && department.ParentId != null)
                {
                    department.ParentId = null;
                    hasChange = true;
                }
            }

            // Cập nhật trưởng phòng
            if (headEmpId != department.HeadEmpId)
            {
                department.HeadEmpId = headEmpId;
                hasChange = true;
            }

            // Luôn cập nhật Department
            _context.Departments.Update(department);

            // --- LUÔN cập nhật ManagerID cho nhân viên ---
            var employees = await _context.Employees
                .Where(e => e.DeptId == deptId)
                .ToListAsync();

            foreach (var emp in employees)
            {
                if (headEmpId.HasValue && emp.EmpId == headEmpId.Value)
                    emp.ManagerId = null; // trưởng phòng
                else
                    emp.ManagerId = headEmpId; // nhân viên còn lại
            }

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

            // Kiểm tra nhân viên
            var employees = await _context.Employees.Where(e => e.DeptId == deptId).ToListAsync();
            if (employees.Any())
                throw new Exception(MessageProvider.GetContent("MSG21", deptId));

            // Kiểm tra các phòng con còn active
            var activeChildDepartments = await _context.Departments
                .Where(d => d.ParentId == deptId && d.Status == "Active")
                .ToListAsync();

            if (activeChildDepartments.Any())
                throw new Exception(MessageProvider.GetContent("MSG22", deptId));

            // Disable department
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
        public async Task<Department> MergeDepartmentsIntoNew(List<int> sourceDeptIds, string newDeptName, string newDeptAbbreviation, int? parentId = null)
        {
            if (sourceDeptIds == null || !sourceDeptIds.Any())
                throw new Exception("Chưa chọn phòng ban nguồn.");

            // Tạo phòng ban đích mới
            var targetDept = new Department
            {
                Name = newDeptName,
                Abbreviation = newDeptAbbreviation,
                ParentId = parentId,
                Status = "Active"
            };
            _context.Departments.Add(targetDept);
            await _context.SaveChangesAsync(); // để có DeptId

            // Lấy tất cả phòng nguồn một lần
            var sourceDepartments = await _context.Departments
                .Where(d => sourceDeptIds.Contains(d.DeptId))
                .ToListAsync();

            // Lấy tất cả nhân viên của các phòng nguồn
            var sourceDeptIdsNullable = sourceDeptIds.Cast<int?>().ToList();
            var employees = await _context.Employees
                .Where(e => sourceDeptIdsNullable.Contains(e.DeptId))
                .ToListAsync();

            // Lấy danh sách trưởng phòng cũ
            var sourceHeads = sourceDepartments
                .Where(d => d.HeadEmpId != null)
                .Select(d => d.HeadEmpId.Value)
                .ToList();

            // Chuyển nhân viên sang phòng mới, reset ManagerId
            foreach (var emp in employees)
            {
                emp.DeptId = targetDept.DeptId;
                emp.ManagerId = null;
                _context.Employees.Update(emp);
            }

            // Chuyển trưởng phòng cũ thành nhân viên bình thường
            if (sourceHeads.Any())
            {
                var headEmployees = await _context.Employees
                    .Where(e => sourceHeads.Contains(e.EmpId))
                    .ToListAsync();

                foreach (var head in headEmployees)
                {
                    head.DeptId = targetDept.DeptId;
                    head.ManagerId = null;
                    _context.Employees.Update(head);
                }
            }

            // Chuyển phòng con sang phòng mới
            var childDepartments = await _context.Departments
                .Where(d => d.ParentId != null && sourceDeptIds.Contains(d.ParentId.Value))
                .ToListAsync();

            foreach (var child in childDepartments)
            {
                child.ParentId = targetDept.DeptId;
                _context.Departments.Update(child);
            }

            // Set trạng thái các phòng nguồn thành "Inactive" và reset trưởng phòng
            foreach (var dept in sourceDepartments)
            {
                if (dept.DeptId == targetDept.DeptId) continue; // phòng mới
                dept.Status = "Inactive";
                dept.HeadEmpId = null;
                _context.Departments.Update(dept);
            }

            await _context.SaveChangesAsync();

            return targetDept;
        }

        public async Task AppointDepartmentHead(int deptId, Guid newHeadId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Kiểm tra phòng ban
                var dept = await _context.Departments.FirstOrDefaultAsync(d => d.DeptId == deptId);
                if (dept == null)
                    throw new Exception(MessageProvider.GetContent("MSG13", deptId));

                // 2. Kiểm tra nhân viên được bổ nhiệm
                var newHeadEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == newHeadId);
                if (newHeadEmp == null)
                    throw new Exception(MessageProvider.GetContent("MSG14"));

                // Kiểm tra xem nhân viên này có thuộc phòng ban không
                if (newHeadEmp.DeptId != deptId)
                {
                    throw new Exception(MessageProvider.GetContent("MSG20"));
                }

                // 3. Xử lý Trưởng phòng CŨ (nếu có và khác người mới)
                if (dept.HeadEmpId.HasValue && dept.HeadEmpId != newHeadId)
                {
                    var oldHeadEmp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == dept.HeadEmpId);
                    if (oldHeadEmp != null)
                    {
                        oldHeadEmp.Position = "Employee"; // Hạ chức xuống nhân viên
                        oldHeadEmp.ManagerId = newHeadId; // Người cũ báo cáo cho người mới
                        _context.Employees.Update(oldHeadEmp);
                    }
                }

                
                newHeadEmp.ManagerId = null; 

                _context.Employees.Update(newHeadEmp);

                // 5. Cập nhật thông tin Phòng ban
                dept.HeadEmpId = newHeadId;
                _context.Departments.Update(dept);

                // 6. Cập nhật ManagerId cho TẤT CẢ nhân viên còn lại trong phòng
                // Lấy tất cả nhân viên trong phòng trừ trưởng phòng mới
                var otherEmployees = await _context.Employees
                    .Where(e => e.DeptId == deptId && e.EmpId != newHeadId)
                    .ToListAsync();

                foreach (var emp in otherEmployees)
                {
                    emp.ManagerId = newHeadId; // Gán manager là trưởng phòng mới
                }

                if (otherEmployees.Any())
                {
                    _context.Employees.UpdateRange(otherEmployees);
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }

    }
}
