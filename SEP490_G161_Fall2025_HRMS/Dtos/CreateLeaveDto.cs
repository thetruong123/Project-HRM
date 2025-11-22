using System;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
	public class CreateLeaveDto
	{
		public Guid EmpId { get; set; }
		public string Type { get; set; } = string.Empty;
		public DateOnly StartDate { get; set; }
		public DateOnly EndDate { get; set; }
		public decimal Days { get; set; }
		public string Reason { get; set; } = string.Empty;
	}
}
	