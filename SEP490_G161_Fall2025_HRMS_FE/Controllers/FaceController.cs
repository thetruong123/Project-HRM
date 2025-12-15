using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class FaceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public FaceController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public IActionResult Index() => View();

        public IActionResult CheckIn() => View();
        public IActionResult CheckOut() => View();
       public IActionResult RegisterFace() => View();

        [HttpPost]
        public async Task<IActionResult> Upload(string empNo, IFormFile image, string actionType)
        {
            if (image == null || image.Length == 0)
                return Json(new { success = false, message = "Vui lòng chụp ảnh khuôn mặt." });

            var client = _httpClientFactory.CreateClient();
            var apiUrl = $"{_config["ApiSettings:PublicUrl"]}/api/face/{actionType}";
            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(empNo), "EmpNo");
            form.Add(new StreamContent(image.OpenReadStream())
            {
                Headers = { ContentType = new MediaTypeHeaderValue("image/jpeg") }
            }, "Image", image.FileName);

            var res = await client.PostAsync(apiUrl, form);
            var content = await res.Content.ReadAsStringAsync();

            return Content(content, "application/json");
        }
    }
}
