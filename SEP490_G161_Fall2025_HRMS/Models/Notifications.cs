namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class Notifications
    {
        public int NotiId { get; set; }        
        public Guid SenderId { get; set; }
        public Guid? ReceiverId { get; set; }
        public int? DeptId { get; set; }
        public string Content{ get; set; }
        public string Description { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public DateTime StartDate{ get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public int Prority { get; set; }
        public virtual Employee Sender { get; set; } = null!;
        public virtual Employee? Receiver { get; set; }
        public virtual Department? Department { get; set; }
        public virtual ICollection<NotificationReceiver> NotificationReceivers { get; set; } = new List<NotificationReceiver>();

    }
}
