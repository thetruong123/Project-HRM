namespace SEP490_G161_Fall2025_HRMS.AI
{
    public class AiEndpointParameter
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Format { get; set; }
        public bool Required { get; set; }
        public string? Description { get; set; }
    }

    public class AiEndpoint
    {
        public string Name { get; set; } = string.Empty;
        public string Api { get; set; } = string.Empty;
        public string Method { get; set; } = "GET";
        public string? Description { get; set; }
        public List<AiEndpointParameter>? Parameters { get; set; }
    }

    public class AiEndpointConfig
    {
        public List<AiEndpoint> Endpoints { get; set; } = new();
    }

}
