using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByIdAsync(int id);
        Task<OperationResult> AddRoleAsync(string name, string description);
        Task<OperationResult> UpdateRoleAsync(RoleUpdateDto newRole);
        Task<OperationResult> DeleteRoleAsync(int id);
        Task<OperationResult> ForceDeleteRoleAsync(int id);
        Task<OperationResult> AddRoleToGroupAsync(int roleId, int groupId);
        Task<OperationResult> RemoveRoleFromGroupAsync(int roleId, int groupId);
        Task<OperationResult> AddRoleToUserAsync(int roleId, int userId);
        Task<OperationResult> RemoveRoleFromUserAsync(int roleId, int userId);
        Task<OperationResult> AddRoleToUsersAsync(int roleId, List<int> userIds);
        Task<OperationResult> RemoveRoleFromUsersAsync(int roleId, List<int> userIds);

    }
}
