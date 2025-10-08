using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly HrmContext _context;
        public RoleRepository(HrmContext context)
        {
            _context = context;
        }

        public Role SetDefault()
        {
            return _context.Roles.FirstOrDefault(r => r.Name.Equals("Employee"));            
        }
    }
}
