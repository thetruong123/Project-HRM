namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class NotificationReceiver
    {
        public int Id { get; set; }
        public int NotiId { get; set; }       // FK tới Notifications
        public Guid ReceiverId { get; set; }  // Nhân viên nhận

        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }

        // Navigation
        public virtual Notifications Notification { get; set; } = null!;
        public virtual Employee Receiver { get; set; } = null!;
    }
}
