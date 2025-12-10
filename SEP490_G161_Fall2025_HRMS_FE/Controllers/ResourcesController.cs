using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS_FE.Models;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class ResourcesController : BaseController
    {
        public ResourcesController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
            : base(httpClientFactory, configuration)
        {
        }

        // 1. Load trang danh sách (Vẫn trả về View HTML ban đầu)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var resources = await GetApiDataAsync<List<ResourceViewModel>>("api/Resources/Get-All-Resources");
            return View(resources ?? new List<ResourceViewModel>());
        }

        // 2. Xử lý Thêm mới (Trả về JSON)
        [HttpPost]
        public async Task<IActionResult> Create(ResourceCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("\n", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { success = false, message = errors });
            }

            var formData = ToMultipartFormData(dto);

            var result = await PostApiDataAsync<object>("api/Resources/Add-New-Resource", formData);
            if (result != null)
            {
                // Ép kiểu dynamic về JsonElement để check property an toàn hơn
                try
                {
                    // Nếu API trả về { success = true, ... }
                    if (IsSuccess(result)) return Ok(result);
                    else return BadRequest(result);
                }
                catch
                {
                    // Fallback nếu không parse được
                    return Ok(result);
                }
            }

            return BadRequest(new { success = false, message = "Lỗi kết nối tới API." });
        }

        // 3. Xử lý Cập nhật (Trả về JSON)
        [HttpPost]
        public async Task<IActionResult> Update(ResourceUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("\n", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(new { success = false, message = errors });
            }

            var formData = ToMultipartFormData(dto);
            var result = await PutApiDataWithFormAsync<object>("api/Resources/Update-Resource", formData);

            if (result != null && IsSuccess(result)) return Ok(result);

            // Nếu thất bại (API trả về 400 hoặc success = false)
            return BadRequest(result ?? new { success = false, message = "Cập nhật thất bại." });
        }

        // 4. Xử lý Xóa (Trả về JSON)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await DeleteApiDataAsync<object>($"api/Resources/Delete-Resource/{id}");

            if (result != null && IsSuccess(result)) return Ok(result);

            // API trả về 400 kèm message lỗi ràng buộc -> Trả về Client để JS hiển thị confirm force delete
            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa." });
        }

        // 5. Xử lý Force Delete (Trả về JSON)
        [HttpPost]
        public async Task<IActionResult> ForceDelete(int id)
        {
            var result = await DeleteApiDataAsync<object>($"api/Resources/Force-Delete-Resource/{id}");

            if (result != null && IsSuccess(result)) return Ok(result);

            return BadRequest(result ?? new { success = false, message = "Lỗi khi xóa vĩnh viễn." });
        }
        //======Private method============/
        // Helper check dynamic result từ API
        private bool IsSuccess(dynamic result)
        {
            try
            {
                // --- Case 1: result là JsonElement ---
                if (result is JsonElement element)
                {
                    if (element.TryGetProperty("success", out var prop))
                    {
                        if (prop.ValueKind == JsonValueKind.True) return true;
                        if (prop.ValueKind == JsonValueKind.False) return false;
                    }
                    return false;
                }

                // --- Case 2: result là Dictionary<string, object> ---
                if (result is IDictionary<string, object> dict)
                {
                    if (dict.TryGetValue("success", out var val))
                        return Convert.ToBoolean(val);

                    return false;
                }

                // --- Case 3: result là ExpandoObject (cũng là IDictionary) ---
                if (result is IDictionary<string, dynamic> dynDict)
                {
                    if (dynDict.TryGetValue("success", out var val))
                        return Convert.ToBoolean(val);

                    return false;
                }

                // --- Case 4: result là object dynamic có property success ---
                var successProp = result.GetType().GetProperty("success");
                if (successProp != null)
                {
                    var value = successProp.GetValue(result);
                    return Convert.ToBoolean(value);
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

    }
}
