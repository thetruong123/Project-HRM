using SEP490_G161_Fall2025_HRMS.Dtos;

using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface INotificationsRepository
    {
        Task<IEnumerable<NotificationDto>> GetAllAsync();
        Task<Notifications?> GetByIdAsync(int id);
        Task<AddNotificationDto> AddAsync(Notifications notification);
        Task<Notifications?> UpdateAsync(int id, Notifications notification);
        Task<bool> DeleteAsync(int id);

        Task<int> GetUnreadCountAsync(Guid empId);
        Task<List<NotificationReceiver>> GetNotificationsForUserAsync(Guid empId);
        Task<NotificationReceiver?> MarkAsReadAsync(Guid receiverId, int notiId);

        Task<List<Notifications>> GetUnreadCompanyAsync();

    }
}
