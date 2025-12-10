using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class OvertimeRequestCreateDto
    {
        public Guid EmpId { get; set; }

        [Required(ErrorMessage = "Ngày tăng ca không được bỏ trống")]
        public DateOnly OtDate { get; set; }

        [Required(ErrorMessage = "Lý do không được bỏ trống")]
        [MaxLength(255)]
        public string Reason { get; set; } = string.Empty;
    }

    public class OvertimeRequestResponseDto
    {
        public int Otid { get; set; }

        public string? EmployeeNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? ApproverName { get; set; }
        public DateOnly Otdate { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? RejectReason { get; set; }
    }

    public class OvertimeRequestApproveDto
    {
        public int RequestId { get; set; }


        public Guid ApproverId { get; set; }

        // Có thể dùng cho tracking khi reject (optional)
        public string? RejectReason { get; set; }

        // ➕ Thông tin cần để tạo OvertimeRecord
        public decimal Hours { get; set; }       // Số giờ làm thêm được duyệt
        public decimal Rate { get; set; }        // Mức rate OT (vd 1.5, 2.0)
        public DateTime? OTDate { get; set; }    // Ngày làm thêm (optional, nếu khác ngày request)
    }
    public class OvertimeRequestRejectDto
    {
        public int RequestId { get; set; }
        public Guid ApproverId { get; set; }
        public string RejectReason { get; set; } = string.Empty;
    }

	public class OvertimeRecordManualCreateDto
	{
		[Required]
		public Guid EmpId { get; set; }

		[Required]
		public DateOnly OtDate { get; set; }

		[Required]
		[Range(0.1, 24, ErrorMessage = "Số giờ phải lớn hơn 0")]
		public decimal Hours { get; set; }

		[Required]
		public decimal Rate { get; set; } // Ví dụ: 1.5, 2.0
	}
}
