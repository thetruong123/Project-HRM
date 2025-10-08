using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Services
{
    public interface IUserService
    {
        User? Login(string username, string password);
        void AddNewUser(string username, string password);
    }
}
