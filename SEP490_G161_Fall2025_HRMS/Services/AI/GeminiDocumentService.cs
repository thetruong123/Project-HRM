using Azure;
using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.AI;
using SEP490_G161_Fall2025_HRMS.AIModels;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace SEP490_G161_Fall2025_HRMS.Services.AI
{
    public class GeminiDocumentService : IGeminiDocumentService
    {
        private readonly HttpClient _httpClient;
        private readonly GeminiConfig _config;
        private readonly ILogger<GeminiDocumentService> _logger;

        public GeminiDocumentService(HttpClient httpClient, IOptionsSnapshot<GeminiConfig> configSnapshot, ILogger<GeminiDocumentService> logger)
        {
            _httpClient = httpClient;
            _config = configSnapshot.Get("Gemini2Config") ?? throw new ArgumentNullException("Gemini2Config not found in appsettings.");
            _logger = logger;

            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public async Task<GeminiEmployeeResult> ProcessResumeAsync(byte[] fileBytes, string fileName)
        {
            string mimeType = GetMimeType(fileName);
            if (string.IsNullOrEmpty(mimeType))
            {
                throw new ArgumentException("Could not determine MIME type for the file, supported: PDF, JPG, JPEG, PNG.");
            }

            string base64File = Convert.ToBase64String(fileBytes);

            string prompt = @"Bạn là một trợ lý nhân sự chuyên nghiệp. Nhiệm vụ: Trích xuất dữ liệu từ hồ sơ 'Sơ yếu lý lịch' (đọc cả 4 trang).

            QUY TẮC TRÍCH XUẤT CHÍNH XÁC:
            1. Họ tên: Tách 'LastName' (Họ đệm) và 'FirstName' (Tên).
            2. Ngày tháng: Chuyển về YYYY-MM-DD.
            3. Địa chỉ (QUAN TRỌNG): 
               - Tìm dòng 'Nơi đăng ký hộ khẩu thường trú' -> gán vào 'PermanentAddress'.
               - Tìm dòng 'Nơi ở hiện nay' -> gán vào 'CurrentAddress'.
               - Lưu ý: Địa chỉ thường rất dài, hãy lấy trọn vẹn nội dung sau dấu hai chấm.
            4. Sức khỏe: Tìm dòng 'Tình hình sức khỏe' (thường ở trang 2 hoặc 3) -> lấy nội dung (ví dụ: Tốt, Bình thường) và chiều cao cân nặng (nếu có) gán vào 'HealthStatus'.
            5. Chuyên môn:
               - 'EducationLevel': Trình độ văn hóa (ví dụ: 12/12).
               - 'Major': Chuyên ngành đào tạo (ví dụ: Công nghệ thông tin, Kế toán...). Đừng lấy 'Đại học' ở đây.
            6. CMND/CCCD: Lấy Số, Ngày cấp, Nơi cấp.
            7. CHính trị: Lấy ngày vào Đảng (PartyEntryDate) và ngày vào Đoàn (UnionEntryDate) nếu có.

            Trả về JSON theo mẫu sau (Nếu không thấy để null):
            {
              ""FirstName"": null,
              ""LastName"": null,
              ""DateOfBirth"": null,
              ""Gender"": null,
              ""PhoneNumber"": null,
              ""Email"": null,
              ""PermanentAddress"": null, 
              ""CurrentAddress"": null,
              ""NativePlace"": null,
              ""CitizenIdNumber"": null,
              ""CitizenIdIssueDate"": null,
              ""CitizenIdIssuePlace"": null,
              ""Ethnicity"": null,
              ""Religion"": null,
              ""EducationLevel"": null,
              ""Major"": null,
              ""TrainingType"": null,
              ""HealthStatus"": null,
              ""PartyEntryDate"": null,
              ""UnionEntryDate"": null
            }";


            var requestBody = new GeminiGenerativeContentRequest
            {
                Contents = new List<GeminiRequestContent>
                {
                    new GeminiRequestContent
                    {
                        Role = "user",
                        Parts = new List<GeminiRequestPart>
                        {
                            new GeminiRequestPart { Text = prompt },
                            new GeminiRequestPart
                            {
                                InlineData = new InlineData
                                {
                                    MimeType = mimeType,
                                    Data = base64File
                                }
                            }
                        }
                    }
                },
                GenerationConfig = new GenerationConfig
                {
                    Temperature = 0.2f,
                    CandidateCount = 1
                }
            };

            var jsonRequest = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var requestUri = $"https://generativelanguage.googleapis.com/v1beta/models/{_config.Model}:generateContent?key={_config.ApiKey}";

            HttpResponseMessage? response = null; // Khai báo response ở ngoài khối try và khởi tạo là null
            string? responseJson = null; // Khai báo responseJson ở ngoài khối try

            try
            {
                _logger.LogInformation($"Sending request to Gemini Document API: {requestUri}\nPayload: {jsonRequest}");
                response = await _httpClient.PostAsync(requestUri, content); // Gán giá trị cho response
                responseJson = await response.Content.ReadAsStringAsync(); // Gán giá trị cho responseJson
                _logger.LogInformation($"Received response from Gemini Document API (Status: {response.StatusCode}):\n{responseJson}");

                response.EnsureSuccessStatusCode();

                var geminiResponse = JsonSerializer.Deserialize<GeminiGenerativeContentResponse>(responseJson);

                if (geminiResponse?.Candidates?.Any() == true && geminiResponse.Candidates[0]?.Content?.Parts?.Any() == true)
                {
                    var textResponse = geminiResponse.Candidates[0].Content.Parts[0].Text;

                    var match = Regex.Match(textResponse ?? "", @"```json\s*(.*?)\s*```", RegexOptions.Singleline);
                    if (match.Success)
                    {
                        textResponse = match.Groups[1].Value.Trim();
                    }
                    else if (textResponse != null && textResponse.Contains("{") && textResponse.Contains("}"))
                    {
                        var firstBrace = textResponse.IndexOf('{');
                        var lastBrace = textResponse.LastIndexOf('}');
                        if (firstBrace >= 0 && lastBrace > firstBrace)
                        {
                            textResponse = textResponse.Substring(firstBrace, lastBrace - firstBrace + 1);
                        }
                    }

                    if (string.IsNullOrEmpty(textResponse))
                    {
                        _logger.LogWarning("Gemini did not return any parsable JSON in the response text part.");
                        return new GeminiEmployeeResult();
                    }

                    var result = JsonSerializer.Deserialize<GeminiEmployeeResult>(textResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return result ?? new GeminiEmployeeResult();
                }

                throw new Exception("Gemini API did not return valid content for document processing.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"HTTP Request Error in GeminiDocumentService: {ex.Message}");
                throw new ApplicationException("Error communicating with Gemini Document API.", ex);
            }
            catch (JsonException ex)
            {
                // Bây giờ responseJson có thể truy cập được và đã có giá trị nếu lỗi xảy ra sau khi đọc content
                _logger.LogError($"JSON Deserialization Error in GeminiDocumentService: {ex.Message} - Raw response: {responseJson}");
                throw new ApplicationException("Error parsing response from Gemini Document API.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError($"An unexpected error occurred in GeminiDocumentService: {ex.Message}");
                throw new ApplicationException("An unexpected error occurred during Gemini document processing.", ex);
            }
        }

        private string GetMimeType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => null,
            };
        }
    }
}
