using SEP490_G161_Fall2025_HRMS.Dtos;

using SEP490_G161_Fall2025_HRMS.Models;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
    public interface INotificationsRepository
    {
        Task<IEnumerable<NotificationDto>> GetAllAsync();
        Task<Notifications?> GetByIdAsync(int id);
        Task<AddNotificationDto?> AddAsync(AddNotificationDto dto);
        Task<Notifications?> UpdateAsync(int id, UpdateNotificationDto dto);
        Task<bool> DeleteAsync(int id);

        Task<int> GetUnreadCountAsync(Guid empId);
        Task<List<NotificationReceiver>> GetNotificationsForUserAsync(Guid empId);
        Task<NotificationReceiver?> MarkAsReadAsync(Guid receiverId, int notiId);

        Task<List<Notifications>> GetUnreadCompanyAsync();

        Task<NotificationDetailDto?> GetDetailViewAsync(int id, Guid? empId = null);

        Task<List<NotificationDto>> GetBySenderIdAsync(Guid senderId);

    }
}
