using System;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
	public class LeaveDto
	{
		public int LeaveId { get; set; }
		public Guid EmpId { get; set; }

		public string? EmpNo { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
		public string Department { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public DateOnly? StartDate { get; set; }
		public DateOnly? EndDate { get; set; }
		public decimal? Days { get; set; }
		public string Status { get; set; } = string.Empty;
		public string? RejectReason { get; set; }
        public Guid? ApproverId { get; set; }
		public string? ApproverName { get; set; }
		public DateTime? RequestedAt { get; set; }
		public DateTime? DecidedAt { get; set; }
	}
}
