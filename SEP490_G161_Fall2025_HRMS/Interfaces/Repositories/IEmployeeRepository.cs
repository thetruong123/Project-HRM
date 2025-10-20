using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetEmployeeById(int EmpId);
        Task AddNewEmp(Employee emp);
        Task<List<Employee>> GetAllEmployees();
        Task UpdateEmp(int empId, Employee emp);
        Task<Employee?> ForceDeleteEmp(int empId);
        Task<Employee?> DisableEmp(int empId);
        Task<Employee?> EnableEmp(int empId);
        Task<bool> VerifyFaceAsync(string empNo, string imagePath);
        Task<bool> RegisterFaceAsync(string empNo, string imagePath);
    }
}
