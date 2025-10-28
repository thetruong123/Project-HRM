using SEP490_G161_Fall2025_HRMS.AI;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Services.AI
{
    public class AiAgentService
    {
        private readonly GeminiService _geminiService;
        private readonly AiEndpointService _endpointService;
        private readonly HttpClient _internalApiClient;
        private readonly ILogger<AiAgentService> _logger;
        public AiAgentService(
            GeminiService geminiService,
            AiEndpointService endpointService,
            IHttpClientFactory httpClientFactory,
            ILogger<AiAgentService> logger)
        {
            _geminiService = geminiService;
            _endpointService = endpointService;
            _internalApiClient = httpClientFactory.CreateClient("InternalApiClient");
            _logger = logger;
        }

        // Phương thức chính sẽ xử lý yêu cầu của người dùng
        public async Task<string> ProcessUserRequest(string userMessage)
        {
            _logger.LogInformation($"Người dùng: {userMessage}");

            // 1. Lấy danh sách các API nội bộ và chuyển đổi thành Gemini Tools
            var allowedEndpoints = _endpointService.GetAllowedEndpoints();
            var geminiTools = ConvertEndpointsToGeminiTools(allowedEndpoints);

            // 2. Gửi yêu cầu ban đầu đến Gemini với danh sách các công cụ
            // Gemini sẽ quyết định có nên gọi công cụ nào không
            var firstGeminiResponse = await _geminiService.SendMessageAsync(userMessage, geminiTools);

            if (firstGeminiResponse?.Candidates == null || !firstGeminiResponse.Candidates.Any())
            {
                _logger.LogWarning("Gemini không đưa ra phản hồi nào.");
                return "Xin lỗi, tôi không thể xử lý yêu cầu của bạn lúc này.";
            }

            var firstCandidate = firstGeminiResponse.Candidates.First();

            // 3. Kiểm tra xem Gemini có muốn gọi một hàm nào không
            var functionCall = firstCandidate.Content?.Parts?.FirstOrDefault(p => p.FunctionCall != null)?.FunctionCall;

            if (functionCall != null)
            {
                _logger.LogInformation($"Gemini muốn gọi hàm: {functionCall.Name} với các đối số: {JsonSerializer.Serialize(functionCall.Args)}");

                // 4. Nếu Gemini muốn gọi hàm, hãy tìm endpoint tương ứng và thực hiện cuộc gọi API
                var apiEndpointName = ConvertToEndpointName(functionCall.Name); // Chuyển đổi tên hàm về tên endpoint gốc
                var selectedEndpoint = allowedEndpoints.FirstOrDefault(e => ConvertToValidFunctionName(e.Name) == functionCall.Name);

                if (selectedEndpoint == null)
                {
                    _logger.LogError($"Không tìm thấy API endpoint cho hàm: {functionCall.Name}");
                    return "Xin lỗi, tôi không thể tìm thấy công cụ phù hợp để thực hiện yêu cầu này.";
                }

                try
                {
                    var apiUrl = selectedEndpoint.Api;
                    var pathParams = new Dictionary<string, string>();
                    var queryParams = new Dictionary<string, string>();

                    // Phân loại tham số cho path và query
                    if (selectedEndpoint.Parameters != null && functionCall.Args != null)
                    {
                        foreach (var param in selectedEndpoint.Parameters)
                        {
                            if (functionCall.Args.TryGetValue(param.Name, out JsonElement value))
                            {
                                var stringValue = value.ToString();

                                // Xử lý chuyển đổi giá trị, ví dụ "hôm nay" thành ngày
                                stringValue = await ConvertParameterValue(param.Name, param.Type, stringValue);

                                if (apiUrl.Contains($"{{{param.Name}}}")) // Là tham số trong path
                                {
                                    pathParams.Add(param.Name, stringValue);
                                }
                                else // Là tham số trong query
                                {
                                    queryParams.Add(param.Name, stringValue);
                                }
                            }
                        }
                    }

                    // Xây dựng URL cuối cùng
                    foreach (var entry in pathParams)
                    {
                        apiUrl = apiUrl.Replace($"{{{entry.Key}}}", entry.Value);
                    }

                    if (queryParams.Any())
                    {
                        var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={kvp.Value}"));
                        apiUrl = $"{apiUrl}?{queryString}";
                    }

                    _logger.LogInformation($"Thực hiện cuộc gọi API nội bộ: {selectedEndpoint.Method} {apiUrl}");

                    // Thực hiện cuộc gọi API nội bộ
                    HttpResponseMessage apiResponse;
                    if (selectedEndpoint.Method.ToUpper() == "GET")
                    {
                        apiResponse = await _internalApiClient.GetAsync(apiUrl);
                    }
                    else
                    {
                        // Bạn có thể mở rộng để xử lý POST, PUT, DELETE nếu cần
                        _logger.LogError($"Phương thức {selectedEndpoint.Method} chưa được hỗ trợ.");
                        return "Xin lỗi, hiện tại tôi chỉ hỗ trợ các yêu cầu GET.";
                    }

                    apiResponse.EnsureSuccessStatusCode(); // Ném ngoại lệ nếu mã trạng thái không thành công
                    var apiData = await apiResponse.Content.ReadAsStringAsync();

                    _logger.LogInformation($"Phản hồi từ API nội bộ: {apiData}");

                    // 5. Gửi kết quả từ API nội bộ trở lại Gemini
                    var history = new List<GeminiRequestContent>
                        {
                            new GeminiRequestContent { Role = "user", Parts = new List<GeminiRequestPart> { new GeminiRequestPart { Text = userMessage } } },
                            new GeminiRequestContent {
                                Role = "function",
                                Parts = new List<GeminiRequestPart> {
                                    new GeminiRequestPart {
                                        FunctionResponse = new GeminiFunctionResponse {
                                            Name = functionCall.Name,
                                            // THAY ĐỔI Ở ĐÂY: Bao bọc apiData vào một đối tượng JSON đơn giản
                                            Response = JsonDocument.Parse($"{{ \"data\": {apiData} }}").RootElement // <--- SỬA DÒNG NÀY
                                        }
                                    }
                                }
                            }
                        };

                    var finalGeminiResponse = await _geminiService.SendMessageAsync(null, geminiTools, history); // Gửi null cho userMessage vì đã có trong history

                    if (finalGeminiResponse?.Candidates == null || !finalGeminiResponse.Candidates.Any())
                    {
                        return "Xin lỗi, tôi không thể tạo câu trả lời cuối cùng từ dữ liệu API.";
                    }

                    var finalAnswer = _geminiService.GetTextFromGeminiResponse(finalGeminiResponse);
                    _logger.LogInformation($"Phản hồi cuối cùng từ Gemini: {finalAnswer}");
                    return finalAnswer ?? "Không có câu trả lời cuối cùng từ AI.";
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError($"Lỗi khi gọi API nội bộ: {ex.Message}");
                    return $"Xin lỗi, có lỗi khi giao tiếp với hệ thống nội bộ: {ex.Message}";
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Lỗi không xác định trong quá trình gọi hàm: {ex.Message}");
                    return $"Xin lỗi, đã xảy ra lỗi không mong muốn: {ex.Message}";
                }
            }
            else
            {
                // 6. Nếu Gemini không muốn gọi hàm, lấy phản hồi text trực tiếp
                var directAnswer = _geminiService.GetTextFromGeminiResponse(firstGeminiResponse);
                _logger.LogInformation($"Gemini trả lời trực tiếp: {directAnswer}");
                return directAnswer ?? "Không có phản hồi.";
            }
        }


        // Thêm hàm helper này vào class AIAgentService
        private string ConvertToEndpointName(string functionName)
        {
            // Đảo ngược quá trình của ConvertToValidFunctionName
            // Ví dụ: "Danh_sách_hồ_sơ_nhân_viên" -> "Danh sách hồ sơ nhân viên"
            var endpoint = _endpointService.GetAllowedEndpoints()
                                   .FirstOrDefault(e => ConvertToValidFunctionName(e.Name) == functionName);
            return endpoint?.Name ?? functionName;
        }

        // Thêm hàm này vào class AIAgentService
        private async Task<string> ConvertParameterValue(string paramName, string paramType, string rawValue)
        {
            // Đây là nơi bạn sẽ xử lý các giá trị tham số đặc biệt
            // Ví dụ: "hôm nay", "hôm qua", "ngày 25/10/2025"
            if (paramType.Equals("string", StringComparison.OrdinalIgnoreCase) && paramName.Equals("day", StringComparison.OrdinalIgnoreCase))
            {
                // Thử chuyển đổi các cụm từ ngày tháng sang định dạng yyyy-MM-dd
                // Bạn có thể mở rộng logic này để xử lý nhiều trường hợp hơn
                if (rawValue.Equals("hôm nay", StringComparison.OrdinalIgnoreCase))
                {
                    return DateTime.Today.ToString("yyyy-MM-dd");
                }
                if (rawValue.Equals("hôm qua", StringComparison.OrdinalIgnoreCase))
                {
                    return DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
                }
                // Có thể thêm logic phức tạp hơn để parse "ngày 25/10/2025"
                // Sử dụng DateTime.TryParseExact nếu bạn có các định dạng cụ thể
                if (DateTime.TryParse(rawValue, out DateTime date)) // Thử parse đơn giản
                {
                    return date.ToString("yyyy-MM-dd");
                }
                // Mở rộng thêm cho các trường hợp "tuần trước", "tháng sau", v.v.
            }
            else if (paramType.Equals("guid", StringComparison.OrdinalIgnoreCase))
            {
                // Kiểm tra xem rawValue có phải là một GUID hợp lệ không
                if (Guid.TryParse(rawValue, out Guid guidValue))
                {
                    return guidValue.ToString();
                }
                // Nếu không phải GUID hợp lệ, có thể cần gọi một API khác để tìm empId từ tên nhân viên
                // Ví dụ: API /get-empId-by-name/{name}
                _logger.LogWarning($"Giá trị '{rawValue}' không phải là GUID hợp lệ cho tham số '{paramName}'.");
                return rawValue; // Trả về nguyên bản, có thể gây lỗi API
            }
            // Đối với các kiểu khác, hoặc nếu không có chuyển đổi đặc biệt, trả về giá trị gốc
            return rawValue;
        }
        private List<GeminiTool> ConvertEndpointsToGeminiTools(List<AiEndpoint> endpoints)
        {
            var functionDeclarations = new List<GeminiFunctionDeclaration>();
            foreach (var endpoint in endpoints)
            {
                var properties = new Dictionary<string, GeminiFunctionParameterProperty>();
                var requiredParams = new List<string>();

                if (endpoint.Parameters != null)
                {
                    foreach (var param in endpoint.Parameters)
                    {
                        properties.Add(param.Name, new GeminiFunctionParameterProperty
                        {
                            Type = param.Type.ToLower() == "guid" ? "string" : param.Type.ToLower(), // Gemini không có kiểu Guid, dùng string
                            Format = param.Format,
                            Description = param.Description
                        });

                        if (param.Required)
                        {
                            requiredParams.Add(param.Name);
                        }
                    }
                }
                functionDeclarations.Add(new GeminiFunctionDeclaration
                {
                    Name = ConvertToValidFunctionName(endpoint.Name), // Chuyển đổi tên endpoint thành tên hàm hợp lệ
                    Description = endpoint.Description ?? endpoint.Name,
                    Parameters = new GeminiFunctionParameters
                    {
                        Properties = properties,
                        Required = requiredParams.Any() ? requiredParams : null
                    }
                });
            }

            return new List<GeminiTool>
                            {
                                new GeminiTool
                                {
                                    FunctionDeclarations = functionDeclarations
                                }
                            };
        }
        // Hàm trợ giúp để chuyển đổi tên thân thiện thành tên hàm hợp lệ (ví dụ: không có khoảng trắng, ký tự đặc biệt)
        private string ConvertToValidFunctionName(string name)
        {
            // Bước 1: Chuẩn hóa chuỗi để loại bỏ dấu (diacritics)
            // và xử lý các ký tự đặc biệt của tiếng Việt như 'đ'
            string normalizedName = name.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalizedName)
            {
                // Loại bỏ các ký tự dấu
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            string withoutDiacritics = sb.ToString().Normalize(NormalizationForm.FormC);

            // Bước 2: Thay thế ký tự 'đ' bằng 'd' và loại bỏ/thay thế các ký tự không hợp lệ khác
            StringBuilder validNameBuilder = new StringBuilder();
            bool firstCharProcessed = false;

            foreach (char c in withoutDiacritics)
            {
                char processedChar = char.ToLowerInvariant(c); // Chuyển sang chữ thường để xử lý nhất quán

                if (processedChar == 'đ') // Xử lý riêng ký tự 'đ'
                {
                    processedChar = 'd';
                }

                // Chấp nhận chữ cái Latin (a-z), số (0-9), gạch dưới (_), dấu chấm (.), dấu hai chấm (:), dấu gạch ngang (-)
                if ((processedChar >= 'a' && processedChar <= 'z') || (processedChar >= '0' && processedChar <= '9') ||
                    processedChar == '_' || processedChar == '.' || processedChar == ':' || processedChar == '-')
                {
                    // Đảm bảo ký tự đầu tiên là chữ cái hoặc gạch dưới (nếu có thể)
                    if (!firstCharProcessed && char.IsDigit(processedChar))
                    {
                        // Nếu ký tự đầu tiên là số, thêm gạch dưới làm tiền tố
                        validNameBuilder.Append('_');
                    }
                    validNameBuilder.Append(processedChar);
                    firstCharProcessed = true;
                }
                else if (char.IsWhiteSpace(c) && firstCharProcessed) // Thay thế khoảng trắng bằng gạch dưới nếu không phải ký tự đầu tiên
                {
                    validNameBuilder.Append('_');
                }
                // Bỏ qua các ký tự khác
            }

            // Nếu chuỗi rỗng sau khi xử lý, trả về một tên mặc định an toàn
            if (validNameBuilder.Length == 0)
            {
                return "default_function";
            }

            // Đảm bảo tên hàm không quá 64 ký tự
            string finalName = validNameBuilder.ToString();
            if (finalName.Length > 64)
            {
                finalName = finalName.Substring(0, 64);
            }

            // Đảm bảo ký tự đầu tiên không phải là số (nếu sau Substring bị thay đổi)
            if (finalName.Length > 0 && char.IsDigit(finalName[0]))
            {
                finalName = "_" + finalName;
            }

            return finalName;
        }
    }
    
}
