using System;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class UpdateLeaveStatusDto
    {
        public int LeaveId { get; set; }  // bắt buộc có
        public Guid ApproverId { get; set; }   // bắt buộc có
        public string? RejectReason { get; set; }
    }

}
