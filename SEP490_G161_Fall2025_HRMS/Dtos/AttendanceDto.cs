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

}
