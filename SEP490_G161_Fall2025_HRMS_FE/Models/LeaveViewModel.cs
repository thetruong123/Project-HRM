namespace SEP490_G161_Fall2025_HRMS_FE.Models.ViewModels
{
	public class LeaveViewModel
	{
		public int LeaveId { get; set; }
		public string EmployeeName { get; set; }
		public string Department { get; set; }
		public string Type { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public int TotalDays { get; set; }
		public string Reason { get; set; }
		public string Status { get; set; }
	}
}
