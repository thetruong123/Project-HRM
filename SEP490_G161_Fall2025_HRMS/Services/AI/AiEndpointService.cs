using SEP490_G161_Fall2025_HRMS.AI;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Services.AI
{
    public class AiEndpointService
    {
        private readonly List<AiEndpoint> _allowedEndpoints;

        public AiEndpointService(IWebHostEnvironment env)
        {
            var filePath = Path.Combine(env.ContentRootPath, "AI", "ai_endpoints.json");
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Không tìm thấy file cấu hình AI endpoint: {filePath}");

            var json = File.ReadAllText(filePath);

            // Deserialize thẳng từ class AiEndpointConfig thay vì JsonDocument
            var config = JsonSerializer.Deserialize<AiEndpointConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _allowedEndpoints = config?.Endpoints ?? new List<AiEndpoint>();
        }

        public List<AiEndpoint> GetAllowedEndpoints() => _allowedEndpoints;

        public AiEndpoint? FindEndpointByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return null;

            return _allowedEndpoints.FirstOrDefault(e =>
                e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (e.Description?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false));
        }
    }
}
