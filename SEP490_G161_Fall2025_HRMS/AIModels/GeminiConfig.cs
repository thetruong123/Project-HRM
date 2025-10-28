using System.Text.Json;
using System.Text.Json.Serialization;

namespace SEP490_G161_Fall2025_HRMS.AI
{
    public class GeminiConfig
    {
        public string Model { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
    }
    public class GeminiRequestPart
    {
        [JsonPropertyName("text")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Text { get; set; }
        [JsonPropertyName("functionCall")]

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public GeminiFunctionCall? FunctionCall { get; set; }
        [JsonPropertyName("functionResponse")]

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public GeminiFunctionResponse? FunctionResponse { get; set; }
        [JsonPropertyName("inlineData")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public InlineData? InlineData { get; set; }
    }

    public class GeminiRequestContent
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;
        [JsonPropertyName("parts")]
        public List<GeminiRequestPart> Parts { get; set; } = new();
    }

    public class GeminiGenerativeContentRequest
    {
        [JsonPropertyName("contents")]
        public List<GeminiRequestContent> Contents { get; set; } = new();
        [JsonPropertyName("tools")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<GeminiTool>? Tools { get; set; }
        [JsonPropertyName("generationConfig")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public GenerationConfig? GenerationConfig { get; set; }
    }

    public class GeminiFunctionDeclaration
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        [JsonPropertyName("parameters")]
        public GeminiFunctionParameters? Parameters { get; set; }
    }

    public class GeminiFunctionParameters
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "object"; // Luôn là object cho các tham số hàm
        [JsonPropertyName("properties")]
        public Dictionary<string, GeminiFunctionParameterProperty>? Properties { get; set; }
        [JsonPropertyName("required")]
        public List<string>? Required { get; set; } // Danh sách các tham số bắt buộc
    }

    public class GeminiFunctionParameterProperty
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;
        [JsonPropertyName("format")]
        public string? Format { get; set; } // Ví dụ: "date"
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class GeminiTool
    {
        [JsonPropertyName("functionDeclarations")]
        public List<GeminiFunctionDeclaration> FunctionDeclarations { get; set; } = new();
    }

    // --- Cấu trúc phản hồi từ Gemini ---
    public class GeminiFunctionCall
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("args")]
        public Dictionary<string, JsonElement>? Args { get; set; } // Các đối số được Gemini trích xuất
    }

    public class GeminiFunctionResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("response")]
        public JsonElement Response { get; set; } // Phản hồi từ API của bạn sau khi được gọi
    }

    public class GeminiResponsePart
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
        [JsonPropertyName("functionCall")]
        public GeminiFunctionCall? FunctionCall { get; set; }
    }

    public class GeminiCandidate
    {
        [JsonPropertyName("content")]
        public GeminiRequestContent? Content { get; set; }
        [JsonPropertyName("finishReason")]
        public string? FinishReason { get; set; }
        [JsonPropertyName("index")]
        public int Index { get; set; }
    }

    public class GeminiGenerativeContentResponse
    {
        [JsonPropertyName("candidates")]
        public List<GeminiCandidate>? Candidates { get; set; }
    }
    public class InlineData
    {
        [JsonPropertyName("mimeType")]
        public string MimeType { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public string Data { get; set; } = string.Empty; // Base64 encoded string
    }
    public class GenerationConfig
    {
        [JsonPropertyName("temperature")]
        public float? Temperature { get; set; } = 0.7f; // Giá trị mặc định

        [JsonPropertyName("topP")]
        public float? TopP { get; set; }

        [JsonPropertyName("topK")]
        public int? TopK { get; set; }

        [JsonPropertyName("candidateCount")]
        public int? CandidateCount { get; set; } = 1;
    }
}
