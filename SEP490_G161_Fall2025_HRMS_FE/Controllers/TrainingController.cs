using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class TrainingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public TrainingController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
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

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null;
        }

        // ================================
        // 1. Danh sách Training
        // ================================
        public async Task<IActionResult> Index(string keyword = "", string status = "")
        {
            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"api/Trainings?keyword={keyword}&status={status}");

            var auth = CheckAuth(response);
            if (auth != null) return auth;

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể tải dữ liệu.";
                return View(new List<Training>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var trainings = JsonSerializer.Deserialize<List<Training>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ViewBag.Keyword = keyword;
            ViewBag.Status = status;

            return View(trainings ?? new List<Training>());
        }

        // ================================
        // 2. Chi tiết Training + học viên
        // ================================
        public async Task<IActionResult> Details(int id)
        {
            var client = GetAuthorizedClient();
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // Gọi song song API
            var taskTraining = client.GetAsync($"api/Trainings/{id}");
            var taskParticipants = client.GetAsync($"api/Trainings/{id}/participants");
            var taskAllEmps = client.GetAsync("api/Employees/list-employee");

            await Task.WhenAll(taskTraining, taskParticipants, taskAllEmps);

            // CheckAuth cho từng API
            var auth1 = CheckAuth(taskTraining.Result);
            if (auth1 != null) return auth1;

            var auth2 = CheckAuth(taskParticipants.Result);
            if (auth2 != null) return auth2;

            var auth3 = CheckAuth(taskAllEmps.Result);
            if (auth3 != null) return auth3;

            // Nếu Training không tồn tại
            if (!taskTraining.Result.IsSuccessStatusCode)
                return RedirectToAction("Index");

            // Deserialize
            var training = JsonSerializer.Deserialize<Training>(
                await taskTraining.Result.Content.ReadAsStringAsync(), opts);

            var participants = taskParticipants.Result.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<List<TrainingParticipant>>(
                    await taskParticipants.Result.Content.ReadAsStringAsync(), opts)
                : new List<TrainingParticipant>();

            var allEmployees = taskAllEmps.Result.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<List<EmployeeDetailsDto>>(
                    await taskAllEmps.Result.Content.ReadAsStringAsync(), opts)
                : new List<EmployeeDetailsDto>();

            ViewBag.Participants = participants;
            ViewBag.AllEmployees = allEmployees;

            return View(training);
        }

        // ================================
        // 3. Tạo mới Training
        // ================================
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Training model)
        {
            var client = GetAuthorizedClient();
            var response = await client.PostAsJsonAsync("api/Trainings", model);

            var auth = CheckAuth(response);
            if (auth != null) return auth;

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);
            return View(model);
        }

        // ================================
        // 4. Training của nhân viên
        // ================================
        public async Task<IActionResult> MyTrainings()
        {
            var empId = User.FindFirst("EmpId")?.Value;
            if (string.IsNullOrEmpty(empId))
                return RedirectToAction("Login", "Auth");

            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"api/Trainings/mine?empId={empId}");

            var auth = CheckAuth(response);
            if (auth != null) return auth;

            if (!response.IsSuccessStatusCode)
                return View(new List<TrainingParticipant>());

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<TrainingParticipant>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(list ?? new List<TrainingParticipant>());
        }

    }
}
