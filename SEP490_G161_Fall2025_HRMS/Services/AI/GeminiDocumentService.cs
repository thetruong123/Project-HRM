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

            string prompt = @"Bạn là một AI chuyên đọc và trích xuất thông tin từ sơ yếu lý lịch hoặc hồ sơ nhân viên.
            Hãy trích xuất các thông tin sau một cách chính xác nhất có thể:
            - Họ (LastName): phần đầu của tên, gồm họ và tên đệm.
            - Tên (FirstName): phần cuối cùng của tên.
            - Ngày sinh (DateOfBirth): Định dạng YYYY-MM-DD. Nếu chỉ có năm và tháng, mặc định ngày là 01.
            - Giới tính (Gender): Nam (Male) hoặc Nữ (Female).
            - Email (Email): Địa chỉ email.
            - Số điện thoại (PhoneNumber): Số điện thoại liên hệ.
            - Địa chỉ (Address): Địa chỉ liên hệ đầy đủ.
            - Vị trí mong muốn (DesiredPosition): Vị trí công việc muốn ứng tuyển.
            - Số Chứng minh nhân dân/Căn cước công dân (CitizenIdNumber): Chỉ lấy các chữ số.
            - Kinh nghiệm làm việc (Experiences): Một mảng các đối tượng, mỗi đối tượng có 'CompanyName' và 'Position'.
            - Kỹ năng (Skills): Một mảng các chuỗi kỹ năng.

            Vui lòng trả về kết quả dưới dạng JSON theo schema sau. Đảm bảo JSON hợp lệ, không có ký tự thừa.
            Nếu không tìm thấy thông tin nào, hãy để giá trị là null hoặc mảng rỗng [] cho Experiences và Skills.
            {
              ""FirstName"": null,
              ""LastName"": null,
              ""DateOfBirth"": null,
              ""Gender"": null,
              ""Email"": null,
              ""PhoneNumber"": null,
              ""Address"": null,
              ""DesiredPosition"": null,
              ""CitizenIdNumber"": null,
              ""Experiences"": [],
              ""Skills"": []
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
