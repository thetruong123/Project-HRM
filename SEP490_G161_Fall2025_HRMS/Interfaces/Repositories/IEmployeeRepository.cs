using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetInacitveEmployees();
        Task<EmployeeDetailsDto?> GetEmployeeById(Guid EmpId);

        Task<List<EmployeeDetailsDto>> GetDeptHeadsByDeptId(int deptId);
         Task<Employee?> GetEmployeeByUserId(int UserId);


        Task<List<EmployeeDetailsDto>> GetAllDeptHeads();
        Task<List<Employee?>> GetEmployeeByDeptId(int depId);

        Task AddNewEmp(Employee emp);
        Task<EmployeeRaw?> AddNewEmployeeRaw(Employee emp);
        Task<EmployeeRaw?> GetEmployeeRawById(int id);
        Task DeleteEmpRaw(int id);
        Task<OperationResult> UpdateEmpRaw(EmployeeRaw emp);
        Task<List<Employee>> GetAllEmployees();
        Task UpdateEmp(Guid empId, Employee emp);
        Task<Employee?> ForceDeleteEmp(Guid empId);
        Task<Employee?> DisableEmp(Guid empId);
        Task<Employee?> EnableEmp(Guid empId);
        Task<OperationResult> VerifyFaceAsync(string empNo, string imagePath);
        Task<List<Attendance?>> GetAttendanceListByDay(DateTime day);
        Task<List<Attendance?>> GetEmpAttendanceListBy(Guid empId, DateTime fromDate, DateTime toDate);
        Task<EmployeeProfileDto?> GetEmpProfileById(Guid empId);
        Task<List<EmployeeProfileDto>> GetAllEmpProfiles();
        Task<OperationResult> UploadAndRegisterFaceAsync(string empNo, IFormFile file);
    }
}
