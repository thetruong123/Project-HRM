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
        public string? EmployeeName { get; set; }
        public string? ApproverName { get; set; }
        public DateOnly Otdate { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
