namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class DailyAttendanceClientDto
    {
        public int Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpNo { get; set; }
        public string EmpFullName { get; set; }
        public string CheckInTime { get; set; }
        public string CheckOutTime { get; set; }
        public string AttendanceDate { get; set; }
        public double TotalWorkingHour { get; set; }
        public double? WorkUnits { get; set; }
        public string CheckedByUserName { get; set; }
        public string Reason { get; set; }
        public string? Status { get; set; }
    }
}
