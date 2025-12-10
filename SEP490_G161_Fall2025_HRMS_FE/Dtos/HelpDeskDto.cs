namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class HelpDeskDto
    {
    }
    public class HelpDeskTicketProgessDto
    {
        public int? TicketId { get; set; }

        public Guid? EmpId { get; set; }

        public Guid? IthandlerId { get; set; }

        public string? ItthandlerName { get; set; }

        public string? PhotoUrl { get; set; }
        public string? EmpName { get; set; }

        public string? EmpNo { get; set; }
        public int? Rating { get; set; }

        public int? Priority { get; set; }

        public string? Comment { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }

    public class HelpDeskLogDto
    {
        public int LogId { get; set; }
        public int? TicketId { get; set; }
        public Guid? ChangedBy { get; set; }
        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }
        public DateTime? ChangedAt { get; set; }
        public string? Note { get; set; }
    }
}
