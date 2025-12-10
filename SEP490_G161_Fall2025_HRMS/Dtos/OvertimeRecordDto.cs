namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class OvertimeRecordDto
    {
        public int RecordId { get; set; }
        public Guid? EmpId { get; set; }
        public string? EmpNo { get; set; }           // Mã nhân viên
        public string? FullName { get; set; }  
        public string? ApproveName { get; set; }
         public string? UpdateName { get; set; }

        public string? Reason { get; set; }

        public DateTime? UpdatedAt { get; set; } // Thời gian cập nhật
        public string? DeptName { get; set; }        // Tên phòng ban
        public DateOnly? Otdate { get; set; }        // Ngày tăng ca
        public decimal? Hours { get; set; }          // Số giờ OT
        public decimal? Rate { get; set; }           // Hệ số lương
        public decimal? Amount { get; set; }  // Số tiền tạm tính

        public int? PayrollId { get; set; }
    }

    public class  AddOvertimeRecord
    {
        

        public Guid? EmpId { get; set; }

        public Guid? ApproveId { get; set; }

        public DateOnly? Otdate { get; set; }

        public decimal? Hours { get; set; }

        public decimal? Rate { get; set; }

        
    }

    public class UpdateOvertimeRecordDto
    {
        public int RecordId { get; set; }

        public Guid? UpdatedBy { get; set; } // Id người cập nhật
       
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }

        public string Reason { get; set; }
    }

}
