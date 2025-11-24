using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        public AttendanceController(IConfiguration config, IHttpClientFactory f)
        {
            _configuration = config;
            _httpClientFactory = f;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Summary()
        {
            return View();
        }

        [HttpGet] 
        public async Task<IActionResult> GetDailyAttendances(int day, int month, int year)
        {
            // Xây dựng relativePath với query string
            var relativePath = $"api/Attendances/daily-attendances?day={day}&month={month}&year={year}";
            var dailyAttendances = await GetApiDataAsync<List<DailyAttendanceClientDto>>(relativePath);

            if (dailyAttendances == null)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve daily attendances.");
            }

            return Json(dailyAttendances);
        }

        [HttpPost]
        public async Task<IActionResult> AddWorkUnit([FromBody] AddWorkUnitRequestDto dto)
        {
            var relativePath = "api/Attendances/add-work-unit";
            var result = await PostJsonApiDataAsync<OperationResultClientDto>(relativePath, dto);

            if (result == null || !result.Success)
            {
                // Trả về lỗi từ API hoặc lỗi chung
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, message = result?.Message ?? "Failed to add work unit." });
            }
            return Json(new { success = true, message = result.Message });
        }
        [HttpPut]
        public async Task<IActionResult> UpdateWorkUnit([FromBody] UpdateWorkUnitRequestDto dto)
        {
            var relativePath = "api/Attendances/update-work-unit";
            var result = await PutJsonApiDataAsync<OperationResultClientDto>(relativePath, dto); 

            if (result == null || !result.Success)
            {
                // Trả về lỗi từ API hoặc lỗi chung
                return StatusCode((int)HttpStatusCode.InternalServerError, new { success = false, message = result?.Message ?? "Failed to update work unit." });
            }
            return Json(new { success = true, message = result.Message });
        }
        [HttpPost]
        public async Task<IActionResult> CreateSummary(int month, int? year)
        {
            var relativePath = $"api/WorkUnit/create-summary?month={month}" + (year.HasValue ? $"&year={year.Value}" : "");
            var result = await PostEmptyApiDataAsync<OperationResultClientDto>(relativePath);

            if (result == null || !result.Success)
            {
                return Json(new { success = false, message = result?.Message ?? "Failed to create summary." });
            }
            return Json(new { success = true, message = result.Message });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSummary(int? month, int? year)
        {
            var relativePath = $"api/WorkUnit/get-all-summary?month={month}" + (year.HasValue ? $"&year={year.Value}" : "");
            var result = await GetApiDataAsync<GetAllSummaryResponseDto>(relativePath);

            if (result == null)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve summaries.");
            }

            return Json(result);
        }
        [HttpPost]
        public async Task<IActionResult> ApproveEmpSummary([FromForm] int empSumId, [FromForm] bool isAprove)
        {
            var formData = new MultipartFormDataContent
                {
                    { new StringContent(empSumId.ToString()), "empSumId" },
                    { new StringContent(isAprove.ToString()), "isAprove" }
                };

            var relativePath = "api/WorkUnit/approve-emp-summary";
            var result = await PostApiDataAsync<OperationResultClientDto>(relativePath, formData);

            if (result == null || !result.Success)
            {
                return Json(new { success = false, message = result?.Message ?? "Failed to approve/reject summary." });
            }
            return Json(new { success = true, message = result.Message });
        }
        [HttpPost]
        public async Task<IActionResult> SendToDirector([FromForm] int month, [FromForm] int? year)
        {
            var relativePath = "api/WorkUnit/send-to-director";

            var formData = new MultipartFormDataContent
                {
                    { new StringContent(month.ToString()), "month" }
                };
            if (year.HasValue)
            {
                formData.Add(new StringContent(year.Value.ToString()), "year");
            }

            var result = await PostApiDataAsync<OperationResultClientDto>(relativePath, formData);

            if (result == null || !result.Success)
            {
                return Json(new { success = false, message = result?.Message ?? "Failed to send summary to director." });
            }
            return Json(new { success = true, message = result.Message });
        }

        //=============Private Method===================//
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

            var token = HttpContext.Session.GetString("JwtToken"); // lấy token từ session
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }
        private async Task<T> GetApiDataAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            string? baseUrl = _configuration["ApiSettings:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl)) return default;
            try
            {
                var builder = new UriBuilder($"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}");

                using var response = await client.GetAsync(builder.Uri);
 
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return default;

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return System.Text.Json.JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return default;
            }
        }
        private async Task<T> PostApiDataAsync<T>(string relativePath, MultipartFormDataContent formData)
        {
            var client = GetAuthorizedClient();
            string? baseUrl = _configuration["ApiSettings:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl)) return default;

            try
            {
                var builder = new UriBuilder($"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}");

                using var response = await client.PostAsync(builder.Uri, formData);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return default;

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return default;
            }
        }
        private async Task<T> PostJsonApiDataAsync<T>(string relativePath, object data)
        {
            var client = GetAuthorizedClient();
            string? baseUrl = _configuration["ApiSettings:BaseUrl"]; // Sử dụng ApiSettings:BaseUrl nhất quán
            if (string.IsNullOrWhiteSpace(baseUrl)) return default;

            try
            {
                var builder = new UriBuilder($"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}");
                var jsonContent = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(data),
                    Encoding.UTF8,
                    "application/json"
                );

                using var response = await client.PostAsync(builder.Uri, jsonContent);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return default;

                // Xử lý lỗi cụ thể từ API (ví dụ: Bad Request)
                if (!response.IsSuccessStatusCode)
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[API ERROR] {response.StatusCode}: {errorJson}");
                    // Nếu API trả về OperationResult, hãy cố gắng deserialize nó
                    try
                    {
                        return System.Text.Json.JsonSerializer.Deserialize<T>(errorJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch
                    {
                        // Nếu không phải OperationResult, trả về default hoặc throw exception
                        return default;
                    }
                }

                var json = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return default;
            }
        }
        private async Task<T> PutJsonApiDataAsync<T>(string relativePath, object data)
        {
            var client = GetAuthorizedClient();
            string? baseUrl = _configuration["ApiSettings:BaseUrl"]; // Sử dụng ApiSettings:BaseUrl nhất quán
            if (string.IsNullOrWhiteSpace(baseUrl)) return default;

            try
            {
                var builder = new UriBuilder($"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}");
                var jsonContent = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(data),
                    Encoding.UTF8,
                    "application/json"
                );

                using var response = await client.PutAsync(builder.Uri, jsonContent);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return default;

                // Xử lý lỗi cụ thể từ API (ví dụ: Bad Request)
                if (!response.IsSuccessStatusCode)
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[API ERROR] {response.StatusCode}: {errorJson}");
                    try
                    {
                        return System.Text.Json.JsonSerializer.Deserialize<T>(errorJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch
                    {
                        return default;
                    }
                }

                var json = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return default;
            }
        }
        private async Task<T> PostEmptyApiDataAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            string? baseUrl = _configuration["ApiSettings:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl)) return default;

            try
            {
                var builder = new UriBuilder($"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}");

                using var response = await client.PostAsync(builder.Uri, null);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return default;

                if (!response.IsSuccessStatusCode)
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[API ERROR] {response.StatusCode}: {errorJson}");
                    try
                    {
                        return System.Text.Json.JsonSerializer.Deserialize<T>(errorJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch
                    {
                        return default;
                    }
                }

                var json = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return default;
            }
        }
    }
}
