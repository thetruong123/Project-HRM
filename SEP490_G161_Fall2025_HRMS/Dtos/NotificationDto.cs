namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class AddNotificationDto
    {
        public Guid SenderId { get; set; }
        public Guid? ReceiverId { get; set; }
        public int? DeptId { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Prority { get; set; }
    }

    public class NotificationDto
    {
        public int NotiId { get; set; }
        public Guid SenderId { get; set; }
        public Guid? ReceiverId { get; set; }
        public int? DeptId { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Prority { get; set; }

        // Thông tin hiển thị thêm
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }
    }

}
