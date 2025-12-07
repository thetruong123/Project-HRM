using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Helpers;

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
                .Where(n => n.Status == "Active" && (n.EndDate == null || n.EndDate >= now))
                .OrderByDescending(n => n.CreateAt)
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
                    Status = n.Status,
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

        public async Task<AddNotificationDto?> AddAsync(AddNotificationDto dto)
        {
            // Validate date range
            if (dto.StartDate > dto.EndDate)
                throw new ArgumentException(MessageProvider.GetContent("MSG135"));

            var notification = new Notifications
            {
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId,
                DeptId = dto.DeptId,
                Content = dto.Content,
                Description = dto.Description,
                CreateAt = DateTime.Now,
                UpdateAt = null,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Prority = dto.Prority,
                Status = "Active"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // return DTO again with saved values
            dto.CreateAt = notification.CreateAt;
            dto.UpdateAt = notification.UpdateAt;

            return dto;
        }



        public async Task<Notifications?> UpdateAsync(int id, UpdateNotificationDto dto)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return null;

            // Validate Start – End
            if (dto.StartDate > dto.EndDate)
                throw new ArgumentException(MessageProvider.GetContent("MSG135"));

            // Update fields
            existing.Content = dto.Content;
            existing.Description = dto.Description;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.Prority = dto.Prority;
            
            existing.ReceiverId = dto.ReceiverId;
            existing.DeptId = dto.DeptId;
            existing.Status = "Active";
            existing.UpdateAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return existing;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null) return false;

            // Soft-delete: mark as Inactive and update timestamp
            existing.Status = "Inactive";
            existing.UpdateAt = DateTime.Now;

            _context.Notifications.Update(existing);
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
                .Where(n => n.Status == "Active" && (
                    // 1. Thông báo chung
                    (n.DeptId == null && n.ReceiverId == null) ||

                    // 2. Thông báo phòng ban
                    (n.DeptId == deptId && n.ReceiverId == null) ||

                    // 3. Thông báo cá nhân
                    (n.DeptId == null && n.ReceiverId == empId)
                ))
                .CountAsync(n =>
                    !_context.NotificationReceivers
                        .Any(nr => nr.NotiId == n.NotiId && nr.ReceiverId == empId && nr.IsRead)
                );

            return unreadCount;
        }


        // Lấy thông báo chưa đọc cho tất cả nhân viên
        public async Task<List<Notifications>> GetUnreadCompanyAsync()
        {
            var now = DateTime.Now;

            var companyNotifications = await _context.Notifications
                .Where(n => n.Status == "Active" && n.ReceiverId == null && n.DeptId == null && (n.EndDate == null || n.EndDate >= now))
                .OrderByDescending(n => n.CreateAt)
                .ToListAsync();

            return companyNotifications;
        }

        public async Task<List<NotificationDto>> GetBySenderIdAsync(Guid senderId)
        {
            var now = DateTime.Now;

            return await _context.Notifications
                .Where(n => n.SenderId == senderId && n.Status == "Active" && (n.EndDate == null || n.EndDate >= now))
                .OrderByDescending(n => n.CreateAt)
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
                    Status = n.Status,
                    SenderName = n.Sender != null
                        ? (n.Sender.FirstName + " " + n.Sender.LastName).Trim()
                        : "Hệ thống",
                    SenderAvatar = n.Sender.PhotoUrl
                })
                .ToListAsync();
        }



        // Lấy tất cả thông báo cho user
        public async Task<List<NotificationReceiver>> GetNotificationsForUserAsync(Guid empId)
        {
            var now = DateTime.Now;

            // Lấy DeptId của employee
            var deptId = await _context.Employees
                .Where(e => e.EmpId == empId)
                .Select(e => e.DeptId)
                .FirstOrDefaultAsync();

            // Lọc notification theo 3 trường hợp và chỉ lấy những thông báo Active và chưa hết hạn
            var notifications = await _context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Department)
                .Where(n =>
                    n.Status == "Active" &&
                    (n.EndDate == null || n.EndDate >= now) &&
                    (
                        // 1. Thông báo chung
                        (n.DeptId == null && n.ReceiverId == null) ||

                        // 2. Thông báo phòng ban
                        (n.DeptId == deptId && n.ReceiverId == null) ||

                        // 3. Thông báo cá nhân
                        (n.DeptId == null && n.ReceiverId == empId)
                    )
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


        // Updated method: mark as read for the given empId (if provided) when returning detail
        public async Task<NotificationDetailDto?> GetDetailViewAsync(int id, Guid? empId = null)
        {
            var noti = await _context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Department)
                .FirstOrDefaultAsync(n => n.NotiId == id);

            if (noti == null) return null;

            // If empId provided, create/update NotificationReceiver to mark as read
            if (empId.HasValue)
            {
                var receiverGuid = empId.Value;
                var record = await _context.NotificationReceivers
                    .FirstOrDefaultAsync(nr => nr.NotiId == id && nr.ReceiverId == receiverGuid);

                if (record == null)
                {
                    record = new NotificationReceiver
                    {
                        NotiId = id,
                        ReceiverId = receiverGuid,
                        IsRead = true,
                        ReadAt = DateTime.UtcNow
                    };
                    _context.NotificationReceivers.Add(record);
                }
                else
                {
                    record.IsRead = true;
                    record.ReadAt = DateTime.UtcNow;
                    _context.NotificationReceivers.Update(record);
                }

                await _context.SaveChangesAsync();
            }

            return new NotificationDetailDto
            {
                NotiId = noti.NotiId,
                Content = noti.Content,
                Description = noti.Description,
                SenderName = noti.Sender != null ? $"{noti.Sender.LastName} {noti.Sender.FirstName}".Trim() : "Hệ thống",
                ReceiverName = noti.Receiver != null ? $"{noti.Receiver.LastName} {noti.Receiver.FirstName}".Trim() : null,
                SenderAvatar = noti.Sender?.PhotoUrl,
                CreateAt = noti.CreateAt,
                StartDate = noti.StartDate,
                EndDate = noti.EndDate,
                Status = noti.Status,
                Priority = noti.Prority, // rename to Priority in model if you changed property name
                DepartmentName = noti.Department?.Name
            };
        }
    }
}
