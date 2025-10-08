using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HrmContext _context;
        public UserRepository(HrmContext context)
        {
            _context = context;
        }
        // Add methods for CRUD operations here
        public User? GetByCredentials(string username, string passwordHash)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash);
        }
        public void AddNewUser(User user)
        {
            _context.Users.Add(user);
        }
        public bool Exsist(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }
    }
}
