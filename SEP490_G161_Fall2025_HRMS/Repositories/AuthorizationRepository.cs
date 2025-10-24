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

    }
}
