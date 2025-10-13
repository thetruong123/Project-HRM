using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Department>? GetDepartmentById(int id);
        Task<List<Department>>? ViewListDepartment();
        Task AddNewDepartment(string name, int? parentId);
        Task AddEmployeeToDepartment(int empId, int depId);
        Task TransferEmployeeToDepartment(int empId, int newDepId);
    }
}
