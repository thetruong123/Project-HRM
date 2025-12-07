using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User>? Login(string username, string passwordHash);
        Task AddNewUser(string username, string password,string email);
        Task<bool> Exist(string username);
        Task SetRole(int userId, int roleId);
        Task<User>? GetUserById(int? userId);

        Task<PagedResult<UserViewDto>> GetUsersAdvancedAsync(string? keyword, int? deptId, int pageIndex, int pageSize);
        Task ResetPasswordAsync(int userId);
        Task<OperationResult> DisableUserById(int userId);
        Task<OperationResult> ActiveUserById(int userId);
    }
}
