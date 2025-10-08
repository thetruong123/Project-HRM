using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        int Complete();
    }
}
