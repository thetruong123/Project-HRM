using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using SEP490_G161_Fall2025_HRMS_FE.Dtos;// Namespace chứa các Model/DTO
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class TrainingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TrainingController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

       
        private HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7193/"); // Đổi port nếu cần

            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        // 1. Danh sách Training (Index)
        public async Task<IActionResult> Index(string keyword = "", string status = "")
        {
            var client = GetAuthorizedClient();
            var response = await client.GetAsync($"api/Trainings?keyword={keyword}&status={status}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var trainings = JsonSerializer.Deserialize<List<Training>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ViewBag.Keyword = keyword;
                ViewBag.Status = status;
                return View(trainings);
            }

            TempData["Error"] = "Không thể tải dữ liệu.";
            return View(new List<Training>());
        }

        // 2. Chi tiết Training + Quản lý học viên (Quan trọng nhất)
        public async Task<IActionResult> Details(int id)
        {
            var client = GetAuthorizedClient();

            // Gọi song song 2 API: Lấy chi tiết Training & Lấy list nhân viên (để chọn thêm vào lớp)
            var taskTraining = client.GetAsync($"api/Trainings/{id}");
            var taskParticipants = client.GetAsync($"api/Trainings/{id}/participants");
            // Giả sử có API lấy tất cả nhân viên để hiện dropdown chọn
            var taskAllEmps = client.GetAsync("api/Employees/list-employee");

            await Task.WhenAll(taskTraining, taskParticipants, taskAllEmps);

            if (!taskTraining.Result.IsSuccessStatusCode) return RedirectToAction("Index");

            var jsonOpts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var training = JsonSerializer.Deserialize<Training>(await taskTraining.Result.Content.ReadAsStringAsync(), jsonOpts);
            var participants = JsonSerializer.Deserialize<List<TrainingParticipant>>(await taskParticipants.Result.Content.ReadAsStringAsync(), jsonOpts);

            // Lấy list nhân viên để đổ vào dropdown (Nếu API chưa có thì dùng list rỗng để tránh lỗi)
            var allEmps = taskAllEmps.Result.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<List<EmployeeDetailsDto>>(await taskAllEmps.Result.Content.ReadAsStringAsync(), jsonOpts)
                : new List<EmployeeDetailsDto>();

            ViewBag.AllEmployees = allEmps;
            ViewBag.Participants = participants;

            return View(training);
        }

        // 3. Tạo mới (GET/POST)
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Training model)
        {
            var client = GetAuthorizedClient();
            var response = await client.PostAsJsonAsync("api/Trainings", model);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync(); // Đọc lỗi từ API trả về
            ModelState.AddModelError("", error);
            return View(model);
        }

        // GET: /Training/MyTrainings
        public async Task<IActionResult> MyTrainings()
        {
            // 1. Lấy EmpId từ User đang đăng nhập ở Frontend (Cookie)
            var empId = User.FindFirst("EmpId")?.Value;

            if (string.IsNullOrEmpty(empId))
            {
                // Nếu không tìm thấy EmpId (ví dụ: Admin đăng nhập nhưng không phải nhân viên)
                return RedirectToAction("Login", "Auth");
            }

            var client = GetAuthorizedClient();

            // 2. Truyền empId sang API qua Query String (?empId=...)
            var response = await client.GetAsync($"api/Trainings/mine?empId={empId}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var myTrainings = JsonSerializer.Deserialize<List<TrainingParticipant>>(json, options);
                return View(myTrainings);
            }

            return View(new List<TrainingParticipant>());
        }


    }
}