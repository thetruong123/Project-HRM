using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Helpers;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class EmployeeCertificationController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public EmployeeCertificationController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            //client.BaseAddress = new Uri("https://localhost:7193/");
            var baseUrl = _configuration["ApiSettings:PublicUrl"] ?? "https://localhost:7193";
            client.BaseAddress = new Uri(baseUrl);
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK, không lỗi
        }
        // ------------------- Lấy danh sách chứng chỉ của nhân viên -------------------
        public async Task<IActionResult> Index(Guid empId)
        {
            try
            {
                var client = GetAuthorizedClient();
                var res = await client.GetAsync($"api/EmployeesCertification/list?empId={empId}");
                var redirect = CheckAuth(res);
                if (redirect != null) return redirect;
                if (!res.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Không lấy được danh sách chứng chỉ.";
                    ViewBag.EmpId = empId; // thêm dòng này
                    return View(new List<EmployeeCertificationDtos>());
                }

                var json = await res.Content.ReadAsStringAsync();
                var certs = JsonSerializer.Deserialize<List<EmployeeCertificationDtos>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var certViewModels = (certs ?? new List<EmployeeCertificationDtos>())
                    .Select(c => new EmployeeCertificationDtos
                    {
                        Id = c.Id,
                        EmpId = c.EmpId,
                        EmpName = c.EmpName,
                        CertificationName = c.CertificationName,
                        Type = c.Type,
                        IssuingOrganization = c.IssuingOrganization,
                        IssueDate = c.IssueDate,
                        ExpirationDate = c.ExpirationDate,
                        Description = c.Description,
                        CredentialUrl = c.CredentialUrl,
                        ThumbnailUrl = CloudinaryHelper.GetThumbnailUrl(c.CredentialUrl),
                        CreatedAt = c.CreatedAt
                    })
                    .ToList();

                ViewBag.EmpId = empId; // thêm dòng này

                return View(certViewModels);
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Lỗi: {ex.Message}";
                ViewBag.EmpId = empId; // fallback
                return View(new List<EmployeeCertificationDtos>());
            }
        }


        [HttpGet]
        public async Task<IActionResult> ChangeRequest(Guid empId)
        {
            if (empId == Guid.Empty)
            {
                TempData["Error"] = "Không hợp lệ hoặc phiên đăng nhập đã hết hạn.";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var client = GetAuthorizedClient();
                var response = await client.GetAsync($"api/EmployeeCertificationRaw/employee/{empId}");
                var redirect = CheckAuth(response);
                if (redirect != null) return redirect;
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không thể tải danh sách yêu cầu chứng chỉ.";
                    ViewBag.EmpId = empId;
                    return View(new List<EmployeeCertificationRawResponseDto>());
                }

                var json = await response.Content.ReadAsStringAsync();
                var certifications = JsonSerializer.Deserialize<List<EmployeeCertificationRawResponseDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<EmployeeCertificationRawResponseDto>();

                ViewBag.EmpId = empId;
                return View(certifications);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi FE: " + ex.Message;
                ViewBag.EmpId = empId;
                return View(new List<EmployeeCertificationRawResponseDto>());
            }
        }
    }

}

