using System;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
	public class UpdateLeaveStatusDto
	{
		public int LeaveId { get; set; }
		public string Status { get; set; } = string.Empty; // "Approved" hoặc "Rejected"
		public Guid ApproverId { get; set; }               // ID người duyệt
		public DateTime DecidedAt { get; set; } = DateTime.UtcNow;
	}
}
