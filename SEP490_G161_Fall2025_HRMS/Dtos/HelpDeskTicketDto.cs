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
	}
}
