using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class OvertimesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OvertimesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/");

            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        [HttpGet]
        public IActionResult OvertimesRequest()
        {
            // Lấy EmpId từ session để điền vào form
            ViewBag.EmpId = HttpContext.Session.GetString("EmpId");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OvertimesRequest(OvertimeRequestCreateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = GetAuthorizedClient();
                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(model),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("api/OvertimeRequests/add-overtime-request", jsonContent);
                var jsonResult = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Nếu API trả về message JSON { "message": "..." }
                    try
                    {
                        var apiMessage = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonResult);
                        ViewBag.Success = apiMessage != null && apiMessage.ContainsKey("message")
                            ? apiMessage["message"]
                            : "Đăng ký tăng ca thành công!";
                    }
                    catch
                    {
                        ViewBag.Success = "Đăng ký tăng ca thành công!";
                    }

                    return View();
                }
                else
                {
                    // Lấy message từ JSON API nếu có
                    try
                    {
                        var apiError = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonResult);
                        ViewBag.Error = apiError != null && apiError.ContainsKey("message")
                            ? apiError["message"]
                            : jsonResult;
                    }
                    catch
                    {
                        ViewBag.Error = jsonResult;
                    }

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> OvertimesRequestHistory()
        {
            var empId = HttpContext.Session.GetString("EmpId");

            if (string.IsNullOrEmpty(empId))
            {
                ViewBag.Error = "Không tìm thấy thông tin nhân viên trong session.";
                return View(new List<OvertimeRequestResponseDto>());
            }

            try
            {
                var client = GetAuthorizedClient();

                var response = await client.GetAsync($"api/OvertimeRequests/by-employee/{empId}");
                var jsonResult = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = jsonResult;
                    return View(new List<OvertimeRequestResponseDto>());
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(jsonResult, options);

                return View(data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View(new List<OvertimeRequestResponseDto>());
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateOvertimeRequest(OvertimeRequestUpdateDto dto)
        {
            var empIdStr = HttpContext.Session.GetString("EmpId");
            if (string.IsNullOrEmpty(empIdStr))
            {
                ViewBag.Error = "Không tìm thấy thông tin nhân viên.";
                return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
            }

            dto.EmpId = Guid.Parse(empIdStr);

            try
            {
                // Chuyển UpdateDto sang CreateDto để gọi API
                var apiDto = new OvertimeRequestCreateDto
                {
                    EmpId = dto.EmpId,
                    OtDate = dto.OtDate,
                    Reason = dto.Reason
                };

                var client = GetAuthorizedClient();
                var jsonContent = new StringContent(JsonSerializer.Serialize(apiDto), Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/OvertimeRequests/update/{dto.OtId}", jsonContent);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = result;
                }
                else
                {
                    ViewBag.Success = "Cập nhật thành công!";
                }

                // Lấy lại danh sách
                var empRequestsResponse = await client.GetAsync($"api/OvertimeRequests/by-employee/{dto.EmpId}");
                var empRequestsJson = await empRequestsResponse.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<List<OvertimeRequestResponseDto>>(empRequestsJson, options);

                return View("OvertimesRequestHistory", data);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("OvertimesRequestHistory", new List<OvertimeRequestResponseDto>());
            }
        }

    }
}
