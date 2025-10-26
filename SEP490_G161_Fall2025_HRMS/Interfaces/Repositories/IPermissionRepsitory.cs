using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IPermissionRepsitory
    {
        Task<List<Permission>> GetAllPermissionsAsync();
        Task<Permission?> GetPermissionByIdAsync(int id);
        Task<OperationResult> AddPermissionAsync(int resId, string action);
        Task<OperationResult> UpdatePermissionAsync(PermissionUpdateDto per);
        Task<OperationResult> DeletePermissionAsync(int id);
        Task<OperationResult> AddRoleToPermissionAsync(int permissionId, int roleId);
        Task<OperationResult> RemoveRoleFromPermissionAsync(int permissionId, int roleId);

    }
}
