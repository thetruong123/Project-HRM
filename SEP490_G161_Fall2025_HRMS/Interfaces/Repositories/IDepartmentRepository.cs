using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Department>? GetDepartmentById(int id);
        Task<List<Department>>? ViewListDepartment(int choice);
        Task AddNewDepartment(string? name, string abbreviation, int? parentId);
        Task AddEmployeeToDepartment(Guid empId, int depId);
        Task TransferEmployeeToDepartment(int empId, int newDepId);
        Task<List<Employee>> GetEmployeesByDepartmentId(int depId);
        Task UpdateDepartment(string? name, string? abbreviation, int? parentId, int deptId, Guid? headEmpId);
        Task ForceDeleteDepartment(int deptId);
        Task DisableDepartment(int deptId);
        Task EnableDepartment(int deptId);
        Task Mergedepartments(int sourceDeptId, int targetDeptId);
    }
}
