using SEP490_G161_Fall2025_HRMS_FE.Dtos;
namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
	public class HelpDeskTicketVM
	{
		public int TicketId { get; set; }
		public string? Title { get; set; }
		public string? Description { get; set; }
		public string? Status { get; set; }
		public DateTime? CreatedAt { get; set; }
        public int? Priority { get; set; }
        public IFormFile? File { get; set; }
        public int? Rating { get; set; }


        public string? Comment { get; set; }

    }

	public class HelpDeskLogVM
	{
		public string? OldStatus { get; set; }
		public string? NewStatus { get; set; }
		public string? Note { get; set; }
		public DateTime? ChangedAt { get; set; }
	}

	public class HelpDeskTicketDetailVM
	{
		public HelpDeskTicketProgessDto? Ticket { get; set; }
		public IEnumerable<HelpDeskLogVM>? Logs { get; set; }
	}
}
