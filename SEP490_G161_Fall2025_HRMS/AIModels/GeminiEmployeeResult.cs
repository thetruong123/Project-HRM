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

        [JsonPropertyName("CitizenIdNumber")]
        public string? CitizenIdNumber { get; set; }

        [JsonPropertyName("Address")]
        public string? Address { get; set; }

        [JsonPropertyName("DesiredPosition")]
        public string? DesiredPosition { get; set; }

        [JsonPropertyName("Experiences")]
        public List<Experience>? Experiences { get; set; } = new List<Experience>();

        [JsonPropertyName("Skills")]
        public List<string>? Skills { get; set; } = new List<string>();
    }
    public class Experience
    {
        [JsonPropertyName("CompanyName")]
        public string? CompanyName { get; set; }

        [JsonPropertyName("Position")]
        public string? Position { get; set; }
    }
}
