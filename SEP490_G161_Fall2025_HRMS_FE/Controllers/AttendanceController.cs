using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class AttendanceController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;

    public AttendanceController(IConfiguration config, IHttpClientFactory f)
    {
        _configuration = config;
        _httpClientFactory = f;
    }

    public IActionResult Index() => View();
    public IActionResult Summary() => View();
    public IActionResult DeptSummary() => View();
    public IActionResult MyAttendance() => View();

    // =================================================================================
    // PUBLIC METHOD
    // =================================================================================
    [HttpGet]
    public async Task<IActionResult> GetAllSummary(
        int? month,
        int? year,
        string keywordName,
        string keywordEmpNo,
        int pageIndex = 1,
        int pageSize = 10)
    {
        // Xây dựng Query String để gọi sang API
        var queryParams = new List<string>();

        if (month.HasValue) queryParams.Add($"month={month}");
        if (year.HasValue) queryParams.Add($"year={year}");

        // Thêm tham số tìm kiếm và phân trang
        if (!string.IsNullOrEmpty(keywordName)) queryParams.Add($"keywordName={Uri.EscapeDataString(keywordName)}");
        if (!string.IsNullOrEmpty(keywordEmpNo)) queryParams.Add($"keywordEmpNo={Uri.EscapeDataString(keywordEmpNo)}");

        queryParams.Add($"pageIndex={pageIndex}");
        queryParams.Add($"pageSize={pageSize}");

        string queryString = string.Join("&", queryParams);
        var relativePath = $"api/WorkUnit/get-all-summary?{queryString}";

        // Gọi API
        var result = await GetApiDataAsync<GetAllSummaryResponseDto>(relativePath);

        if (result == null)
        {
            return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve summaries.");
        }

        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetDailyAttendances(int day, int month, int year)
    {
        var relativePath = $"api/Attendances/daily-attendances?day={day}&month={month}&year={year}";
        var dailyAttendances = await GetApiDataAsync<List<DailyAttendanceClientDto>>(relativePath);

        if (dailyAttendances == null)
            return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve daily attendances.");

        return Json(dailyAttendances);
    }
    [HttpGet]
    public async Task<IActionResult> GetMonthlySummary(int month, int year)
    {
        // Gọi sang: api/Attendances/monthly-summary
        var relativePath = $"api/Attendances/monthly-summary?month={month}&year={year}";

        // Lưu ý: Đổi kiểu trả về thành List<MonthlySummaryDto> giống bên API
        // Hoặc dùng dynamic/object nếu lười tạo class DTO ở MVC
        var result = await GetApiDataAsync<object>(relativePath);

        if (result == null)
            return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve monthly summary.");

        return Json(result);
    }
    [HttpPost]
    public async Task<IActionResult> SaveAttendance([FromBody] SaveAttendanceRequest dto)
    {
        // Gọi sang: api/Attendances/save-attendance
        var relativePath = "api/Attendances/save-attendance";
        var result = await PostJsonApiDataAsync<OperationResultClientDto>(relativePath, dto);

        if (result == null)
            return Json(new { success = false, message = "Lỗi kết nối Server." });

        // API trả về OperationResult (Success, Message)
        return Json(new { success = result.Success, message = result.Message });
    }


    [HttpPost]
    public async Task<IActionResult> CreateSummary(int month, int? year)
    {
        var relativePath = $"api/WorkUnit/create-summary?month={month}" + (year.HasValue ? $"&year={year.Value}" : "");
        var result = await PostEmptyApiDataAsync<OperationResultClientDto>(relativePath);

        if (result == null || !result.Success)
            return Json(new { success = false, message = result?.Message ?? "Failed to create summary." });

        return Json(new { success = true, message = result.Message });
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
            return Json(new { success = false, message = result?.Message ?? "Failed to approve/reject summary." });

        return Json(new { success = true, message = result.Message });
    }

    [HttpPost]
    public async Task<IActionResult> SendToDirector([FromForm] int month, [FromForm] int? year)
    {
        var relativePath = "api/WorkUnit/send-to-director";
        var formData = new MultipartFormDataContent { { new StringContent(month.ToString()), "month" } };
        if (year.HasValue) formData.Add(new StringContent(year.Value.ToString()), "year");

        var result = await PostApiDataAsync<OperationResultClientDto>(relativePath, formData);

        if (result == null || !result.Success)
            return Json(new { success = false, message = result?.Message ?? "Failed to send summary to director." });

        return Json(new { success = true, message = result.Message });
    }

    [HttpGet]
    public async Task<IActionResult> GetDeptSummary(int? month, int? year)
    {
        var relativePath = $"api/WorkUnit/get-dept-summary?month={month}&year={year}";
        var deptSummaries = await GetApiDataAsync<List<DepartmentSummaryDto>>(relativePath);

        if (deptSummaries == null)
            return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve department summaries.");

        return Json(deptSummaries);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveDeptSummary([FromForm] int deptSumId, [FromForm] bool isAprove)
    {
        var formData = new MultipartFormDataContent
        {
            { new StringContent(deptSumId.ToString()), "deptSumId" },
            { new StringContent(isAprove.ToString()), "isAprove" }
        };

        var relativePath = "api/WorkUnit/approve-dept-summary";
        var result = await PostApiDataAsync<OperationResultClientDto>(relativePath, formData);

        if (result == null || !result.Success)
            return Json(new { success = false, message = result?.Message ?? "Failed to approve/reject department summary." });

        return Json(new { success = true, message = result.Message });
    }
    [HttpPost]
    public async Task<IActionResult> LockDeptSummary([FromForm] int deptSumId, [FromForm] bool isLock)
    {
        var formData = new MultipartFormDataContent
            {
                { new StringContent(deptSumId.ToString()), "deptSumId" },
                { new StringContent(isLock.ToString()), "isLock" }
            };

        var relativePath = "api/WorkUnit/lock-dept-summary";
        var result = await PostApiDataAsync<OperationResultClientDto>(relativePath, formData);

        if (result == null || !result.Success)
            return Json(new { success = false, message = result?.Message ?? "Failed to lock/unlock department summary." });

        return Json(new { success = true, message = result.Message });
    }
    [HttpGet]
    public async Task<IActionResult> GetAttendancesByEmpId(int? month, int? year)
    {
        // Nếu không truyền month/year, lấy tháng năm hiện tại
        if (!month.HasValue)
            month = DateTime.Now.Month;

        if (!year.HasValue)
            year = DateTime.Now.Year;

        var relativePath = $"api/Attendances/get-attendances-by-empId?month={month}&year={year}";
        var attendances = await GetApiDataAsync<List<DailyAttendanceClientDto>>(relativePath);

        if (attendances == null)
            return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to retrieve attendances.");

        return Json(attendances);
    }
    [HttpGet]
    public async Task<IActionResult> ExportExcel(int month, int year)
    {
        var client = GetAuthorizedClient();
        var response = await client.GetAsync($"api/Attendances/export-excel?month={month}&year={year}");

        if (response.IsSuccessStatusCode)
        {
            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BangChamCong_{month}_{year}.xlsx");
        }
        return BadRequest("Không thể xuất file Excel.");
    }

    // =================================================================================
    // PRIVATE METHODS 
    // =================================================================================

    private HttpClient GetAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient();

        // 1. Lấy BaseUrl từ Config thay vì Hardcode
        string? baseUrl = _configuration["ApiSettings:PublicUrl"];
        if (!string.IsNullOrEmpty(baseUrl))
        {
            // Đảm bảo URL kết thúc bằng dấu /
            if (!baseUrl.EndsWith("/")) baseUrl += "/";
            client.BaseAddress = new Uri(baseUrl);
        }

        var token = HttpContext.Session.GetString("JwtToken");
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }

    // Generic Helper để deserialize
    private T? DeserializeResponse<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch
        {
            return default;
        }
    }

    private async Task<T> GetApiDataAsync<T>(string relativePath)
    {
        var client = GetAuthorizedClient();
        try
        {
            // client.BaseAddress đã được set, chỉ cần truyền relativePath
            using var response = await client.GetAsync(relativePath);

            if (response.StatusCode == HttpStatusCode.NotFound) return default;
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return DeserializeResponse<T>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR GET] {ex.Message}");
            return default;
        }
    }

    private async Task<T> PostApiDataAsync<T>(string relativePath, MultipartFormDataContent formData)
    {
        var client = GetAuthorizedClient();
        try
        {
            using var response = await client.PostAsync(relativePath, formData);

            if (response.StatusCode == HttpStatusCode.NotFound) return default;
            // Cho phép đọc nội dung lỗi nếu request thất bại logic (400, 500)
            if (!response.IsSuccessStatusCode)
            {
                var errorJson = await response.Content.ReadAsStringAsync();
                return DeserializeResponse<T>(errorJson);
            }

            var json = await response.Content.ReadAsStringAsync();
            return DeserializeResponse<T>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR POST FORM] {ex.Message}");
            return default;
        }
    }

    private async Task<T> PostJsonApiDataAsync<T>(string relativePath, object data)
    {
        var client = GetAuthorizedClient();
        try
        {
            var jsonContent = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(relativePath, jsonContent);

            if (response.StatusCode == HttpStatusCode.NotFound) return default;

            // Xử lý cả trường hợp success và error (ví dụ trả về OperationResult false)
            var json = await response.Content.ReadAsStringAsync();
            return DeserializeResponse<T>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR POST JSON] {ex.Message}");
            return default;
        }
    }

    private async Task<T> PutJsonApiDataAsync<T>(string relativePath, object data)
    {
        var client = GetAuthorizedClient();
        try
        {
            var jsonContent = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            using var response = await client.PutAsync(relativePath, jsonContent);

            if (response.StatusCode == HttpStatusCode.NotFound) return default;

            var json = await response.Content.ReadAsStringAsync();
            return DeserializeResponse<T>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR PUT] {ex.Message}");
            return default;
        }
    }

    private async Task<T> PostEmptyApiDataAsync<T>(string relativePath)
    {
        var client = GetAuthorizedClient();
        try
        {
            using var response = await client.PostAsync(relativePath, null);

            if (response.StatusCode == HttpStatusCode.NotFound) return default;

            var json = await response.Content.ReadAsStringAsync();
            return DeserializeResponse<T>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR POST EMPTY] {ex.Message}");
            return default;
        }
    }
}