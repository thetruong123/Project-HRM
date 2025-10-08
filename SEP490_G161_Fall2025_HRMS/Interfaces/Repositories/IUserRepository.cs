using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface IUserRepository
    {
        User? GetByCredentials(string username, string passwordHash);
        void AddNewUser(User user);
        bool Exsist(string username);
    }
}
