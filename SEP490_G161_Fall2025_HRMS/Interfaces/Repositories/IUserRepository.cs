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

        Task<IEnumerable<User>> GetUsers(string? status = null);

        Task ChangePassword(int userId, string currentPassword, string newPassword);
        Task<User?> ResetPassword(int userId, string? tempPassword = null);

        Task<User?> DisableUserById(int userId);
    }
}
