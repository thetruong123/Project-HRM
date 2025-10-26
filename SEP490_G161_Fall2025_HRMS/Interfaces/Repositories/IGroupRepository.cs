using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IGroupRepository
    {
        Task<List<Group>> GetAllGroupsAsync();
        Task<OperationResult> AddGroup(string name, string description);
        Task<Group?> GetGroupByIdAsync(int groupId);
        Task<OperationResult> DeleteGroup(int groupId);
        Task<OperationResult> UpdateGroupAsync(int groupId, string name, string description);
        Task<OperationResult> AddEmployeeToGroup(int groupId, int userId);
        Task<OperationResult> RemoveEmployeeFromGroup(int groupId, int userId);
        Task<OperationResult> MoveUsersFromGroupToGroupAsync(int sourceGroupId, int targetGroupId);
    }
}
