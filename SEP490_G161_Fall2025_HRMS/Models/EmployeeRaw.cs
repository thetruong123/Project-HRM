namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class EmployeeRaw
    {
        public int Id { get; set; }
        public string? EmpNo { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Dob { get; set; }
        public string? Gender { get; set; }

        // Thông tin liên hệ & CCCD
        public string? CitizenIdNumber { get; set; } // CCCD
        public string? CitizenIdIssueDate { get; set; } // Ngày cấp (PDF có trường này)
        public string? CitizenIdIssuePlace { get; set; } // Nơi cấp (PDF có trường này)
        public string? Address { get; set; } // Hộ khẩu thường trú  
        public string? CurrentAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; } // email liên hệ,k phải mail công ty\
        public int? DeptId { get; set; }
        // --- CÁC TRƯỜNG MỚI CẦN THÊM (Dựa trên PDF trang 1 & 2) ---
        public string? NativePlace { get; set; }        // Nguyên quán
        public string? Ethnicity { get; set; }          // Dân tộc
        public string? Religion { get; set; }           // Tôn giáo
        public string? EducationLevel { get; set; }     // Trình độ văn hóa (ví dụ: 12/12)
        public string? Major { get; set; }              // Trình độ chuyên môn / Nghề nghiệp
        public string? TrainingType { get; set; }       // Loại hình đào tạo (Chính quy, tại chức...)
        public string? HealthStatus { get; set; }       // Tình hình sức khỏe
        public string? PartyEntryDate { get; set; }     // Ngày vào Đảng (nếu có)
        public string? UnionEntryDate { get; set; }     // Ngày vào Đoàn (nếu có)
    }
}
