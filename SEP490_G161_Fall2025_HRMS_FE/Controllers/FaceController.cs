using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class FaceController : BaseController
    {
        public FaceController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
            : base(httpClientFactory, configuration)
        {
        }

        public IActionResult Index() => View();

        public IActionResult CheckIn() => View();
        public IActionResult CheckOut() => View();
        public IActionResult RegisterFace() => View();
        // --- ACTION XỬ LÝ CHECK-IN ---
        [HttpPost]
        public async Task<IActionResult> CheckInAction(string empNo, IFormFile image)
        {
            if (string.IsNullOrEmpty(empNo) || image == null)
            {
                return BadRequest(new { message = "Vui lòng nhập mã và chụp ảnh." });
            }

            try
            {
                // 1. Tạo Multipart Form
                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(empNo), "EmpNo");

                // Convert IFormFile sang StreamContent
                using var stream = image.OpenReadStream();
                var imageContent = new StreamContent(stream);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
                form.Add(imageContent, "Image", image.FileName);

                // 2. Gọi API Backend thông qua BaseController
                // Dùng 'object' hoặc 'dynamic' để hứng JSON trả về (bao gồm cả lỗi)
                var result = await PostApiDataAsync<object>("api/Face/check-in", form);

                // 3. Trả kết quả về cho View
                // Lưu ý: Nếu BaseController trả về null nghĩa là có lỗi Exception hoặc parse JSON
                if (result == null)
                {
                    return BadRequest(new { message = "Không nhận được phản hồi từ Server API." });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi FE: " + ex.Message });
            }
        }
        // --- ACTION XỬ LÝ CHECK-OUT ---
        [HttpPost]
        public async Task<IActionResult> CheckOutAction(string empNo, IFormFile image)
        {
            if (string.IsNullOrEmpty(empNo) || image == null)
            {
                return BadRequest(new { message = "Vui lòng nhập mã và chụp ảnh." });
            }

            try
            {
                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(empNo), "EmpNo");

                using var stream = image.OpenReadStream();
                var imageContent = new StreamContent(stream);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
                form.Add(imageContent, "Image", image.FileName);

                var result = await PostApiDataAsync<object>("api/Face/check-out", form);

                if (result == null)
                {
                    return BadRequest(new { message = "Không nhận được phản hồi từ Server API." });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi FE: " + ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Upload(string empNo, IFormFile image, string actionType)
        {
            if (string.IsNullOrEmpty(empNo) || image == null || image.Length == 0)
            {
                return BadRequest(new { message = "Vui lòng nhập mã và chụp ảnh." });
            }

            try
            {
                // 1. Tạo form data
                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(empNo), "EmpNo");

                using var stream = image.OpenReadStream();
                var imageContent = new StreamContent(stream);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue(image.ContentType);
                form.Add(imageContent, "Image", image.FileName);

                // 2. Xác định Endpoint API dựa trên actionType (check-in, check-out, register)
                // Lưu ý: actionType phải khớp với route bên API (VD: "register")
                string apiPath = $"api/face/{actionType}";

                // 3. Gọi qua BaseController
                var result = await PostApiDataAsync<object>(apiPath, form);

                if (result == null)
                {
                    return BadRequest(new { message = "Không nhận được phản hồi từ Server API." });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi FE Upload: " + ex.Message });
            }
        }
    }
}
