namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class OvertimeRequestCreateDto
    {
        public Guid EmpId { get; set; }
        public DateOnly OtDate { get; set; }
        public string Reason { get; set; } = "";
    }

    public class OvertimeRequestResponseDto
    {
        public int OtId { get; set; }
        public Guid EmpId { get; set; }

        public string EmployeeName { get; set; } = ""; // Tên người gửi yêu cầu

        public DateTime RequestDate { get; set; }
        public DateOnly OtDate { get; set; }
        public string Reason { get; set; } = "";
        public string Status { get; set; } = "";

        public Guid? ApproverId { get; set; }
        public string? ApproverName { get; set; } // Tên người duyệt

        public DateTime? ApprovedAt { get; set; }
        public string? RejectReason { get; set; }
    }
    public class OvertimeRequestUpdateDto
    {
        public int OtId { get; set; }
        public Guid EmpId { get; set; }
        public DateOnly OtDate { get; set; }
        public string Reason { get; set; } = "";
    }
}
