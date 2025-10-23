using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class AuthorizationRepository
    {
        private readonly HrmContext _context;
        public AuthorizationRepository(HrmContext context)
        {
            _context = context;
        }
        public async Task<List<Group>?> GetGroupByUserId(int userId)
        {
            var user = await _context.Users.Include( u=> u.Groups)
                .FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return null;
            }
            
            
            return user.Groups.ToList();
        }
    }
}
