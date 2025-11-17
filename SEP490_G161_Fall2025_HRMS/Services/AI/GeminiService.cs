using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.AI;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SEP490_G161_Fall2025_HRMS.Services.AI
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly GeminiConfig _config;
        private readonly ILogger<GeminiService> _logger;
        public GeminiService(HttpClient httpClient, IOptions<GeminiConfig> config, ILogger<GeminiService> logger)
        {
            _httpClient = httpClient;
            _config = config.Value;
            _logger = logger;
        }
        public async Task<GeminiGenerativeContentResponse?> SendMessageAsync(string userMessage,
            List<GeminiTool>? tools = null,
            List<GeminiRequestContent>? history = null)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_config.Model}:generateContent?key={_config.ApiKey}";
            var contents = history ?? new List<GeminiRequestContent>();
            if (userMessage != null) // Chỉ thêm userMessage nếu nó không null
            {
                contents.Add(new GeminiRequestContent
                {
                    Role = "user",
                    Parts = new List<GeminiRequestPart> { new GeminiRequestPart { Text = userMessage } }
                });
            }
            var payload = new GeminiGenerativeContentRequest
            {
                Contents = contents,
                Tools = tools // Gán tools vào payload
            };
            // Sử dụng JsonSerializerOptions để dễ đọc hơn trong log (chỉ để debug)
            var serializerOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true // Để JSON được định dạng đẹp mắt trong log
            };
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
            // Ghi log payload gửi đi
            _logger.LogInformation($"Gửi yêu cầu đến Gemini:\nURL: {url}\nPayload: {json}");

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
                
            var response = await _httpClient.SendAsync(request);


            var responseJson = await response.Content.ReadAsStringAsync();
            // Ghi log phản hồi từ Gemini (ngay cả khi lỗi)
            _logger.LogInformation($"Nhận phản hồi từ Gemini (Status: {response.StatusCode}):\n{responseJson}");
            response.EnsureSuccessStatusCode(); 
            var geminiResponse = JsonSerializer.Deserialize<GeminiGenerativeContentResponse>(responseJson);

            return geminiResponse;
        }
        public string? GetTextFromGeminiResponse(GeminiGenerativeContentResponse? response)
        {
            return response?.Candidates?
                .FirstOrDefault()?
                .Content?
                .Parts?
                .FirstOrDefault(p => p.Text != null)?
                .Text;
        }
    }
}

