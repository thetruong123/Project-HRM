namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class NotificationDetailViewModel
    {
        public int NotiId { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
        public string SenderName { get; set; }
        public string SenderAvatar { get; set; }

        public string? ReceiverName { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
        public int Priority { get; set; }
        public string? DepartmentName { get; set; }
    }
}
