using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
    public class NotificationsRepository : INotificationsRepository
    {
        private readonly HrmContext _context;

        public NotificationsRepository(HrmContext context)
        {
            _context = context;
        }

        public async Task<List<Notifications>> GetAllAsync()
        {
            return await _context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Receiver)
                .Include(n => n.Department)
                .OrderByDescending(n => n.CreateAt)
                .ToListAsync();
        }

        public async Task<Notifications?> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Receiver)
                .Include(n => n.Department)
                .FirstOrDefaultAsync(n => n.NotiId == id);
        }

        public async Task<Notifications> AddAsync(Notifications notification)
        {
            notification.CreateAt = DateTime.UtcNow;
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task<Notifications?> UpdateAsync(int id, Notifications notification)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return null;

            existing.Content = notification.Content;
            existing.Description = notification.Description;
            existing.StartDate = notification.StartDate;
            existing.EndDate = notification.EndDate;
            existing.Prority = notification.Prority;
            existing.ReceiverId = notification.ReceiverId;
            existing.DeptId = notification.DeptId;
            existing.UpdateAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return false;

            _context.Notifications.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
