namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class LeaveDtos
    {
        public int LeaveId { get; set; }
        public Guid EmpId { get; set; }

        public string? EmpNo { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int? Days { get; set; }
        public string Status { get; set; } = string.Empty;
        public Guid? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public DateTime? RequestedAt { get; set; }
        public DateTime? DecidedAt { get; set; }

        public string? RejectReason { get; set; }

    }
    public class LeaveCreateDto
    {
        public Guid EmpId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int RemainingLeaveDays { get; set; }

        // form fields (bind on POST)
        public string Type { get; set; } = "Phép năm";
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    }

    public class UpdateLeaveStatusDto
    {
        public int LeaveId { get; set; }

        public Guid ApproverId { get; set; }   // bắt buộc có
    }
    public class CreateLeaveDto
    {
        public Guid EmpId { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }


    }
}
