using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IHttpClientFactory _httpClientFactory;
        protected readonly IConfiguration _configuration;
        public BaseController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        protected HttpClient GetAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient();
            // Use InternalUrl for server-side calls (from container to container)
            string? baseUrl = _configuration["ApiSettings:InternalUrl"] ?? _configuration["ApiSettings:PublicUrl"];
            if (!string.IsNullOrEmpty(baseUrl))
            {
                if (!baseUrl.EndsWith("/")) baseUrl += "/";
                client.BaseAddress = new Uri(baseUrl);
            }

            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json")); 
            // Bỏ dòng trên để tránh xung đột khi gửi MultipartForm
            return client;
        }

        protected T? DeserializeResponse<T>(string json)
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

        // GET
        protected async Task<T?> GetApiDataAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            try
            {
                using var response = await client.GetAsync(relativePath);
                if (response.StatusCode == HttpStatusCode.NotFound) return default;

                var json = await response.Content.ReadAsStringAsync();

                // Nếu API trả về lỗi (400, 500), vẫn cố gắng đọc content để lấy message lỗi
                if (!response.IsSuccessStatusCode)
                {
                    // Log hoặc xử lý tùy ý
                }

                return DeserializeResponse<T>(json);
            }
            catch
            {
                return default;
            }
        }

        // POST (Multipart Form)
        protected async Task<T?> PostApiDataAsync<T>(string relativePath, MultipartFormDataContent formData)
        {
            var client = GetAuthorizedClient();
            try
            {
                using var response = await client.PostAsync(relativePath, formData);
                var json = await response.Content.ReadAsStringAsync();
                return DeserializeResponse<T>(json);
            }
            catch
            {
                return default;
            }
        }

        // PUT (Multipart Form - BỔ SUNG để phục vụ Update Resource)
        protected async Task<T?> PutApiDataWithFormAsync<T>(string relativePath, MultipartFormDataContent formData)
        {
            var client = GetAuthorizedClient();
            try
            {
                using var response = await client.PutAsync(relativePath, formData);
                var json = await response.Content.ReadAsStringAsync();
                return DeserializeResponse<T>(json);
            }
            catch
            {
                return default;
            }
        }

        // DELETE (BỔ SUNG)
        protected async Task<T?> DeleteApiDataAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            try
            {
                using var response = await client.DeleteAsync(relativePath);
                // Đọc response dù thành công hay thất bại (để lấy message lỗi check ràng buộc)
                var json = await response.Content.ReadAsStringAsync();
                return DeserializeResponse<T>(json);
            }
            catch
            {
                return default;
            }
        }

        // Helper chuyển Object sang MultipartFormDataContent
        protected MultipartFormDataContent ToMultipartFormData(object obj)
        {
            var form = new MultipartFormDataContent();
            if (obj == null) return form;

            foreach (var prop in obj.GetType().GetProperties())
            {
                var value = prop.GetValue(obj);
                if (value != null)
                {
                    form.Add(new StringContent(value.ToString()!), prop.Name);
                }
            }
            return form;
        }
        protected async Task<T?> PostEmptyApiDataAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            try
            {
                using var response = await client.PostAsync(relativePath, null); // Body null
                var json = await response.Content.ReadAsStringAsync();
                return DeserializeResponse<T>(json);
            }
            catch { return default; }
        }
        protected async Task<T?> PostJsonApiDataAsync<T>(string relativePath, object data)
        {
            var client = GetAuthorizedClient(); // Hàm lấy client có kèm Token đã viết trước đó
            try
            {
                // 1. Serialize object data thành chuỗi JSON
                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(data),
                    Encoding.UTF8,
                    "application/json"
                );

                // 2. Gửi POST
                using var response = await client.PostAsync(relativePath, jsonContent);

                // 3. Đọc kết quả trả về
                // Lưu ý: Dù API trả về 200 hay 400, ta đều đọc content để lấy message lỗi (nếu có)
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return DeserializeResponse<T>(jsonResponse);
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                return default;
            }
        }
        protected async Task<IActionResult?> HandleAuthAsync(HttpResponseMessage resp)
        {
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Auth");

            if (resp.StatusCode == HttpStatusCode.Forbidden)
                return RedirectToAction("AccessDenied", "Auth");

            return null; // OK
        }

        protected async Task<(IActionResult? auth, T? data)> CallPostAsync<T>(
    string relativePath,
    HttpContent content)
        {
            var client = GetAuthorizedClient();
            using var resp = await client.PostAsync(relativePath, content);

            var redirect = await HandleAuthAsync(resp);
            var json = await resp.Content.ReadAsStringAsync();
            var data = DeserializeResponse<T>(json);

            return (redirect, data);
        }

        protected async Task<(IActionResult? auth, T? data)> CallPutAsync<T>(
    string relativePath,
    HttpContent content)
        {
            var client = GetAuthorizedClient();
            using var resp = await client.PutAsync(relativePath, content);

            var redirect = await HandleAuthAsync(resp);
            var json = await resp.Content.ReadAsStringAsync();
            var data = DeserializeResponse<T>(json);

            return (redirect, data);
        }

        protected async Task<(IActionResult? auth, T? data)> CallDeleteAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            using var resp = await client.DeleteAsync(relativePath);

            var redirect = await HandleAuthAsync(resp);
            var json = await resp.Content.ReadAsStringAsync();
            var data = DeserializeResponse<T>(json);

            return (redirect, data);
        }

        protected async Task<(IActionResult? auth, T? data)> CallGetAsync<T>(string relativePath)
        {
            var client = GetAuthorizedClient();
            using var resp = await client.GetAsync(relativePath);

            var redirect = await HandleAuthAsync(resp);
            var json = await resp.Content.ReadAsStringAsync();
            var data = DeserializeResponse<T>(json);

            return (redirect, data);
        }

    }
}
