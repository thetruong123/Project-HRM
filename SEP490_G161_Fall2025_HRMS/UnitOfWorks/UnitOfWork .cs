using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Interfaces.UnitOfWork;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HrmContext _context;
        public IUserRepository Users { get; }
        public IRoleRepository Roles { get; }

        public UnitOfWork(HrmContext context, IUserRepository users, IRoleRepository roles)
        {
            _context = context;
            Users = users;
            Roles = roles;
        }
        public int Complete()
        {
            return _context.SaveChanges();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
