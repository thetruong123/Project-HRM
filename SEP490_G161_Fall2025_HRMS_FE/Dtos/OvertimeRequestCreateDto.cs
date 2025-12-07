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

        public string? EmployeeNo { get; set; }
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

	public class OvertimeRequestApproveDto
	{
		public int RequestId { get; set; }
		public Guid ApproverId { get; set; } // Backend sẽ tự lấy từ token, nhưng cứ để đây nếu cần
		public decimal Hours { get; set; }   // Số giờ duyệt thực tế
		public decimal Rate { get; set; }    // Hệ số lương (1.5, 2.0...)
	}

	public class OvertimeRequestRejectDto
	{
        public Guid ApproverId { get; set; }
        public int RequestId { get; set; }
		public string RejectReason { get; set; } = string.Empty;
	}

	public class OvertimeRecordManualCreateDto
	{
		public Guid EmpId { get; set; }

        public Guid ApproveId { get; set; }
        public DateOnly OtDate { get; set; }
		public decimal Hours { get; set; }
		public decimal Rate { get; set; }
	}
}
