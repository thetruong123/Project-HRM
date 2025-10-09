using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IUserRepository
    {
        User? Login(string username, string passwordHash);
        void AddNewUser(string username, string password,string email);
        bool Exist(string username);
        void SetRole(int userId, int roleId);
    }
}
