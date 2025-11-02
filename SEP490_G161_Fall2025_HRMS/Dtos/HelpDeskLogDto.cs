namespace SEP490_G161_Fall2025_HRMS.DTOs
{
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
