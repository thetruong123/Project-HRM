using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IGroupRepository
    {
        Task<List<Group>> GetAllGroupsAsync();
        Task<Group?> GetGroupByIdAsync(int groupId);
        Task<OperationResult> AddGroupAsync(string name, string description);
        Task<OperationResult> UpdateGroupAsync(int groupId, string name, string description);

        // Xóa
        Task<OperationResult> DeleteGroupAsync(int groupId); // Xóa an toàn
        Task<OperationResult> ForceDeleteGroupAsync(int groupId); // Xóa cưỡng chế

        // Single User Action
        Task<OperationResult> AddUserToGroupAsync(int groupId, int userId);
        Task<OperationResult> RemoveUserFromGroupAsync(int groupId, int userId);

        // Bulk User Actions (Mới thêm cho đúng nghiệp vụ)
        Task<OperationResult> AddGroupToUsersAsync(int groupId, List<int> userIds);
        Task<OperationResult> RemoveGroupFromUsersAsync(int groupId, List<int> userIds);

        // Tiện ích
        Task<OperationResult> MoveUsersFromGroupToGroupAsync(int sourceGroupId, int targetGroupId);
    }
}
