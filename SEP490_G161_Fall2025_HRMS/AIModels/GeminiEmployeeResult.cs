using System.Text.Json.Serialization;

namespace SEP490_G161_Fall2025_HRMS.AIModels
{
    public class GeminiEmployeeResult
    {
        [JsonPropertyName("FirstName")]
        public string? FirstName { get; set; }
        [JsonPropertyName("LastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("DateOfBirth")]
        public string? DateOfBirth { get; set; } // Giữ dạng string để dễ dàng xử lý ngày tháng từ nhiều định dạng khác nhau

        [JsonPropertyName("Gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("Email")]
        public string? Email { get; set; }

        [JsonPropertyName("PhoneNumber")]
        public string? PhoneNumber { get; set; }

        //Giấy tờ tùy thân
        [JsonPropertyName("CitizenIdNumber")]
        public string? CitizenIdNumber { get; set; }
        [JsonPropertyName("CitizenIdIssueDate")]
        public string? CitizenIdIssueDate { get; set; } // Ngày cấp

        [JsonPropertyName("CitizenIdIssuePlace")]
        public string? CitizenIdIssuePlace { get; set; } // Nơi cấp

        // --- Địa chỉ ---
        [JsonPropertyName("PermanentAddress")]
        public string? PermanentAddress { get; set; } // Hộ khẩu thường trú (Trang 1)

        [JsonPropertyName("CurrentAddress")]
        public string? CurrentAddress { get; set; } // Nơi ở hiện nay (Trang 1)

        [JsonPropertyName("NativePlace")]
        public string? NativePlace { get; set; } // Nguyên quán (Trang 2)


        [JsonPropertyName("DesiredPosition")]
        public string? DesiredPosition { get; set; }

        // --- Thông tin nhân thân khác (Trang 2) ---
        [JsonPropertyName("Ethnicity")]
        public string? Ethnicity { get; set; } // Dân tộc

        [JsonPropertyName("Religion")]
        public string? Religion { get; set; } // Tôn giáo

        [JsonPropertyName("EducationLevel")]
        public string? EducationLevel { get; set; } // Trình độ văn hóa (12/12...)

        [JsonPropertyName("Major")]
        public string? Major { get; set; } // Trình độ chuyên môn

        [JsonPropertyName("TrainingType")]
        public string? TrainingType { get; set; } // Loại hình đào tạo

        [JsonPropertyName("HealthStatus")]
        public string? HealthStatus { get; set; } // Tình trạng sức khỏe

        [JsonPropertyName("PartyEntryDate")]
        public string? PartyEntryDate { get; set; } // Ngày vào Đảng

        [JsonPropertyName("UnionEntryDate")]
        public string? UnionEntryDate { get; set; } // Ngày vào Đoàn
    }
}
