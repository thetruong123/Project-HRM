using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Models;
using static SEP490_G161_Fall2025_HRMS.Dtos.ChangePasswordDto;


namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User>? Login(string username, string passwordHash);
        Task AddNewUser(string username, string password,string email);
        Task<bool> Exist(string username);
        Task SetRole(int userId, int roleId);
        Task<User>? GetUserById(int? userId);


        Task ChangePassword(int userId, string currentPassword, string newPassword);
        Task<User?> ResetPassword(int userId, string? tempPassword = null);

     

        Task<PagedResult<UserViewDto>> GetUsersAdvancedAsync(string? keyword, int? deptId, int pageIndex, int pageSize);
        Task ResetPasswordAsync(int userId);
        Task<OperationResult> DisableUserById(int userId);
        Task<OperationResult> ActiveUserById(int userId);

    }
}
