namespace SEP490_G161_Fall2025_HRMS.DTOs
{
	public class HelpDeskTicketDto
	{
		public int TicketId { get; set; }
		public Guid? EmpId { get; set; }
		public string? Title { get; set; }
		public string? Description { get; set; }
		public string? Status { get; set; }
		public DateTime? CreatedAt { get; set; }

        public int? Priority { get; set; }
        public IFormFile? File { get; set; } = null!;
    }

	public class HelpDeskTicketProgessDto
    {
		public int? TicketId { get; set; }

        public Guid? EmpId { get; set; }

		public string? EmpName { get; set; }

		public Guid? IthandlerId { get; set; }

		public string? PhotoUrl { get; set; }

        public int? Rating { get; set; }

        public int? Priority { get; set; }

        public string? Comment { get; set; }

        public string? ItthandlerName { get; set; }
        public string? EmpNo { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
    }

    public class TicketRatingDto
    {
        public int? Rating { get; set; }        // 1-5
        public string? Comment { get; set; }   // Bình luận (có thể null)
    }

    public class UpdatePriorityDto
    {
        public int TicketId { get; set; }
        public int NewPriority { get; set; }
        public Guid? ChangedBy { get; set; }
    }


}
