using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class GroupsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public GroupsController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }
        private IActionResult? CheckAuth(HttpResponseMessage resp)
        {
            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK, không lỗi
        }
        // Tạo client có token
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

        // Load danh sách Group
        public async Task<IActionResult> Index()
        {
            var client = GetAuthorizedClient();

            var res = await client.GetAsync("api/groups/get-all-groups");


            if (!res.IsSuccessStatusCode)
            {
                return View(new List<GroupVM>());
            }

            var json = await res.Content.ReadAsStringAsync();

            var groups = JsonSerializer.Deserialize<List<GroupVM>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(groups);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GroupVM vm)
        {
            var client = GetAuthorizedClient();
            var form = new MultipartFormDataContent();
            form.Add(new StringContent(vm.Name), "Name");
            form.Add(new StringContent(vm.Description ?? ""), "Description");

            await client.PostAsync("api/groups/add-group", form);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Update(GroupVM vm)
        {
            var client = GetAuthorizedClient();
            var form = new MultipartFormDataContent();
            form.Add(new StringContent(vm.GroupId.ToString()), "GroupId");
            form.Add(new StringContent(vm.Name), "Name");
            form.Add(new StringContent(vm.Description ?? ""), "Description");

            await client.PutAsync("api/groups/update-group", form);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = GetAuthorizedClient();
            await client.DeleteAsync($"api/groups/delete-group/{id}");
            return Ok();
        }

    }
}
