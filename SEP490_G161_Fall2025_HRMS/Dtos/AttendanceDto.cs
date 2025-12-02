namespace SEP490_G161_Fall2025_HRMS.Dtos
{
    public class DailyAttendanceDto
    {
        public int Id { get; set; } // ID của bản ghi chấm công (từ entity Attendance)
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; } // Mã nhân viên
        public string EmpFullName { get; set; } // Tên đầy đủ của nhân viên
        public string CheckInTime { get; set; } // Định dạng chuỗi cho Check-In (hh:mm)
        public string CheckOutTime { get; set; } // Định dạng chuỗi cho Check-Out (hh:mm)
        public string AttendanceDate { get; set; } // Định dạng chuỗi cho Date (MM/dd/yyyy)
        public double TotalWorkingHour { get; set; }
        public double? WorkUnits { get; set; } // Có thể null
        public string CheckedByUserName { get; set; } // Tên người kiểm tra (từ Employee hoặc User)
        public string Reason { get; set; } // Lý do (có thể null)
        public string? Status { get; set; }
    }
    public class DayCellDto
    {
        public string Symbol { get; set; } = ""; // Ký hiệu hiển thị (X, P, KP...)
        public string Color { get; set; } = "";  // Màu sắc (nếu cần tô màu Xanh/Đỏ)
    }

    // DTO cho từng dòng (Từng nhân viên)
    public class MonthlySummaryDto
    {
        public Guid EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpNo { get; set; }
        public string DeptName { get; set; }

        // Dữ liệu 31 ngày (Key là ngày 1, 2, 3... Value là thông tin ô)
        public Dictionary<int, DayCellDto> DailyData { get; set; } = new Dictionary<int, DayCellDto>();

        // 3 Cột tổng hợp cuối bảng
        public float TotalSalaryPaid { get; set; } = 0; // Cột 32: Hưởng lương
        public float TotalUnpaid { get; set; } = 0;     // Cột 33: Không lương
        public float TotalInsurance { get; set; } = 0;  // Cột 34: BHXH
    }
    public class SaveAttendanceDto
    {
        public Guid TargetEmpId { get; set; }   // Id của nhân viên được chấm
        public DateOnly Date { get; set; }      // Ngày chấm công (yyyy-MM-dd)
        public float WorkUnit { get; set; }     // Số công (0, 0.5, 1...)
        public string Symbol { get; set; } = "";// Ký hiệu (X, P, KP...)
        public string? Reason { get; set; }     // Lý do/Ghi chú
    }

}
