namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class OvertimeRecordDto
    {
        public int RecordId { get; set; }
        public Guid? EmpId { get; set; }
        public string? EmpNo { get; set; }           // Mã nhân viên
        public string? FullName { get; set; }
        public string? ApproveName { get; set; }

        public string? DeptName { get; set; }        // Tên phòng ban
        public DateOnly? Otdate { get; set; }        // Ngày tăng ca
        public decimal? Hours { get; set; }          // Số giờ OT
        public decimal? Rate { get; set; }           // Hệ số lương
        public decimal? Amount { get; set; }         // Số tiền tạm tính

        public int? PayrollId { get; set; }

        public string? UpdateName { get; set; }
        public DateTime? UpdatedAt { get; set; } // Thời gian cập nhật
        public string? Reason { get; set; }
    }
   

}
