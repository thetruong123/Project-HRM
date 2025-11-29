using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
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

        // Lấy tất cả thông báo (dành cho admin)
        public async Task<IEnumerable<NotificationDto>> GetAllAsync()
        {
            var now = DateTime.Now;

            return await _context.Notifications
                .Where(n => n.EndDate == null || n.EndDate >= now)
                .OrderByDescending(n => n.CreateAt)  // ⬅ trước Select
                .Select(n => new NotificationDto
                {
                    NotiId = n.NotiId,
                    SenderId = n.SenderId,
                    ReceiverId = n.ReceiverId,
                    DeptId = n.DeptId,
                    Content = n.Content,
                    Description = n.Description,
                    CreateAt = n.CreateAt,
                    UpdateAt = n.UpdateAt,
                    StartDate = n.StartDate,
                    EndDate = n.EndDate,
                    Prority = n.Prority,
                    SenderName = n.Sender != null
                        ? (n.Sender.FirstName + " " + n.Sender.LastName).Trim()
                        : "Hệ thống",
                    SenderAvatar = n.Sender.PhotoUrl
                })
                .ToListAsync();
        }



        public async Task<Notifications?> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Department)
                .FirstOrDefaultAsync(n => n.NotiId == id);
        }

        public async Task<AddNotificationDto> AddAsync(Notifications notification)
        {
            // Set creation date
            notification.CreateAt = DateTime.Now;

            // Add to DB
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Map to DTO
            var dto = new AddNotificationDto
            {
                SenderId = notification.SenderId,
                ReceiverId = notification.ReceiverId,
                DeptId = notification.DeptId,
                Content = notification.Content,
                Description = notification.Description,
                CreateAt = notification.CreateAt,
                UpdateAt = notification.UpdateAt,
                StartDate = notification.StartDate,
                EndDate = notification.EndDate,
                Prority = notification.Prority
            };

            return dto;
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

        // MARK AS READ: tạo record khi đọc nếu chưa có
        public async Task<NotificationReceiver> MarkAsReadAsync(Guid empId, int notiId)
        {
            var record = await _context.NotificationReceivers
                .FirstOrDefaultAsync(nr => nr.ReceiverId == empId && nr.NotiId == notiId);

            if (record == null)
            {
                record = new NotificationReceiver
                {
                    ReceiverId = empId,
                    NotiId = notiId,
                    IsRead = true,
                    ReadAt = DateTime.UtcNow
                };
                _context.NotificationReceivers.Add(record);
            }
            else
            {
                record.IsRead = true;
                record.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return record;
        }

        // Lấy số thông báo chưa đọc cho user
        public async Task<int> GetUnreadCountAsync(Guid empId)
        {
            // Lấy DeptId của employee
            var deptId = await _context.Employees
                .Where(e => e.EmpId == empId)
                .Select(e => e.DeptId)
                .FirstOrDefaultAsync();

            var unreadCount = await _context.Notifications
                .Where(n =>
                    // 1. Thông báo chung
                    (n.DeptId == null && n.ReceiverId == null) ||

                    // 2. Thông báo phòng ban
                    (n.DeptId == deptId && n.ReceiverId == null) ||

                    // 3. Thông báo cá nhân
                    (n.DeptId == null && n.ReceiverId == empId)
                )
                .CountAsync(n =>
                    !_context.NotificationReceivers
                        .Any(nr => nr.NotiId == n.NotiId && nr.ReceiverId == empId && nr.IsRead)
                );

            return unreadCount;
        }


        // Lấy thông báo chưa đọc cho tất cả nhân viên
        public async Task<List<Notifications>> GetUnreadCompanyAsync()
        {
            var companyNotifications = await _context.Notifications
        .Where(n => n.ReceiverId == null && n.DeptId == null) // toàn công ty
        .OrderByDescending(n => n.CreateAt)
        .ToListAsync();

            return companyNotifications;
        }


        // Lấy tất cả thông báo cho user
        public async Task<List<NotificationReceiver>> GetNotificationsForUserAsync(Guid empId)
        {
            // Lấy DeptId của employee
            var deptId = await _context.Employees
                .Where(e => e.EmpId == empId)
                .Select(e => e.DeptId)
                .FirstOrDefaultAsync();

            // Lọc notification theo 3 trường hợp
            var notifications = await _context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Department)
                .Where(n =>
                    // 1. Thông báo chung
                    (n.DeptId == null && n.ReceiverId == null) ||

                    // 2. Thông báo phòng ban
                    (n.DeptId == deptId && n.ReceiverId == null) ||

                    // 3. Thông báo cá nhân
                    (n.DeptId == null && n.ReceiverId == empId)
                )
                .OrderByDescending(n => n.CreateAt)
                .ToListAsync();

            // Map thành NotificationReceiver tạm thời nếu chưa có record
            var result = new List<NotificationReceiver>();
            foreach (var n in notifications)
            {
                var record = await _context.NotificationReceivers
                    .FirstOrDefaultAsync(nr => nr.NotiId == n.NotiId && nr.ReceiverId == empId);

                if (record == null)
                {
                    record = new NotificationReceiver
                    {
                        NotiId = n.NotiId,
                        ReceiverId = empId,
                        IsRead = false
                    };
                }

                record.Notification = n;
                result.Add(record);
            }

            return result.OrderByDescending(r => r.Notification.CreateAt).ToList();
        }

    }
}
