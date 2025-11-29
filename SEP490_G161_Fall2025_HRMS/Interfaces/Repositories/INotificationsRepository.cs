using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface INotificationsRepository
    {
        Task<List<Notifications>> GetAllAsync();
        Task<Notifications?> GetByIdAsync(int id);
        Task<Notifications> AddAsync(Notifications notification);
        Task<Notifications?> UpdateAsync(int id, Notifications notification);
        Task<bool> DeleteAsync(int id);
    }
}
