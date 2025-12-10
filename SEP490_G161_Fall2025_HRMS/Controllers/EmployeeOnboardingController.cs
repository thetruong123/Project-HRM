using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.AIModels;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = ("Per-EmployeeOnboarding-Manage"))]
    public class EmployeeOnboardingController : ControllerBase
    {
        private readonly IGeminiDocumentService _geminiDocumentService;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<EmployeeOnboardingController> _logger;
        public EmployeeOnboardingController(IGeminiDocumentService geminiDocumentService, IEmployeeRepository employeeRepository, ILogger<EmployeeOnboardingController> logger)
        {
            _geminiDocumentService = geminiDocumentService;
            _employeeRepository = employeeRepository;
            _logger = logger;
        }
        [HttpPost("add-from-resume")]
        [Consumes("multipart/form-data")]
        [Authorize(Policy = "Per-EmployeeOnboarding-Manage")]
        public async Task<IActionResult> AddEmployeeFromResume([FromForm] AddEmployeeFromResumeDto input)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var file = input.File;
            var deptId = input.DeptId;
            if (file == null || file.Length == 0)
            {
                return BadRequest("Vui lòng tải lên một file sơ yếu lý lịch.");
            }

            // Kiểm tra định dạng file
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest("Chỉ chấp nhận file PDF, JPG, JPEG, PNG.");
            }

            try
            {
                // Đọc nội dung file thành byte array
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }
                // Gửi file đến Gemini để trích xuất thông tin
                var geminiResult = await _geminiDocumentService.ProcessResumeAsync(fileBytes, file.FileName);

                if (geminiResult == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Không thể trích xuất thông tin từ sơ yếu lý lịch.");
                }

                // 2. Map dữ liệu từ Gemini sang Employee Entity
                var employeeEntity = MapGeminiToEmployeeEntity(geminiResult, deptId);

                // 3. Lưu vào bảng Raw (gọi Repository)
                var data = await _employeeRepository.AddNewEmployeeRaw(employeeEntity);
                return Ok(data);
            }
            catch (ApplicationException ex)
            {
                _logger.LogError(ex, $"Application Error: {ex.Message}");
                return BadRequest(ex.Message); // Trả về lỗi do ứng dụng xử lý
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while adding employee from resume.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Đã xảy ra lỗi không mong muốn.");
            }
        }
        [Authorize(Policy = "Per-EmployeeOnboarding-Manage")]
        [HttpGet("get-emp-raw/{id}")]
        public async Task<IActionResult> GetEmpRawById(int id)
        {
            var result = await _employeeRepository.GetEmployeeRawById(id);
            return Ok(result);
        }
        [Authorize(Policy = "Per-EmployeeOnboarding-Manage")]
        [HttpPost("add-emp-from-raw")]
        public async Task<IActionResult> AddEmpFromRaw(int empRawId)
        {
            // 1. Lấy dữ liệu thô từ bảng tạm
            var empRaw = await _employeeRepository.GetEmployeeRawById(empRawId);
            if (empRaw == null)
            {
                return NotFound($"Không tìm thấy hồ sơ tạm với ID {empRawId}.");
            }

            // 2. Khởi tạo Entity Employee và map TOÀN BỘ dữ liệu
            var employeeEntity = new Employee
            {
                // --- Thông tin cơ bản ---
                FirstName = empRaw.FirstName,
                LastName = empRaw.LastName,
                Gender = empRaw.Gender,
                Dob = empRaw.Dob, // Trong Raw là DateOnly? nên gán trực tiếp
                DeptId = empRaw.DeptId,

                // --- Liên hệ ---
                PhoneNumber = empRaw.PhoneNumber,
                // Lưu ý: Email cá nhân từ CV sẽ bị ghi đè bởi Email công ty trong Repository
                // Nếu muốn giữ email cá nhân, bạn cần thêm trường PersonalEmail vào bảng Employee

                // --- Địa chỉ (Map theo logic đã thêm ở bước trước) ---
                Address = empRaw.CurrentAddress,               // Nơi ở hiện tại
                PermanentAddress = empRaw.Address, // Hộ khẩu thường trú (nếu Raw có cột này)
                NativePlace = empRaw.NativePlace,       // Nguyên quán

                // --- Giấy tờ tùy thân (CCCD) ---
                CitizenIdNumber = empRaw.CitizenIdNumber,
                CitizenIdIssuePlace = empRaw.CitizenIdIssuePlace,
                // Cần parse từ string sang DateOnly nếu trong Raw lưu string
                CitizenIdIssueDate = ParseStringToDateOnly(empRaw.CitizenIdIssueDate),

                // --- Hồ sơ chi tiết (Sơ yếu lý lịch) ---
                Ethnicity = empRaw.Ethnicity,           // Dân tộc
                Religion = empRaw.Religion,             // Tôn giáo
                EducationLevel = empRaw.EducationLevel, // Trình độ văn hóa
                Major = empRaw.Major,                   // Chuyên môn
                TrainingType = empRaw.TrainingType,     // Loại hình đào tạo
                HealthStatus = empRaw.HealthStatus,     // Sức khỏe

                // --- Chính trị ---
                PartyEntryDate = ParseStringToDateOnly(empRaw.PartyEntryDate),
                UnionEntryDate = ParseStringToDateOnly(empRaw.UnionEntryDate),

                // --- Trạng thái ---
                Status = "Active"
            };

            try
            {
                // 3. Gọi Repository để sinh mã NV, tạo User và lưu vào DB chính
                await _employeeRepository.AddNewEmp(employeeEntity);

                // 4. Xóa bản ghi trong bảng Raw sau khi duyệt thành công
                await _employeeRepository.DeleteEmpRaw(empRawId);

                return Ok(employeeEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi thêm nhân viên từ hồ sơ thô.");
                return BadRequest($"Lỗi hệ thống: {ex.Message}");
            }
        }

        [Authorize(Policy = "Per-EmployeeOnboarding-Manage")]
        [HttpPut("update-emp-raw")]
        public async Task<IActionResult> UpdateEmpRaw([FromBody] EmployeeRaw emp)
        {
            var result = await _employeeRepository.UpdateEmpRaw(emp);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
        [Authorize(Policy = "Per-EmployeeOnboarding-Manage")]
        [HttpDelete("reject-emp-raw/{id}")]
        public async Task<IActionResult> RejectEmpRaw(int id)
        {
            await _employeeRepository.DeleteEmpRaw(id);
            return Ok();
        }
        // --- HÀM MAPPING CHI TIẾT ---
        private Employee MapGeminiToEmployeeEntity(GeminiEmployeeResult res, int deptId)
        {
            var emp = new Employee();

            // 1. Thông tin cơ bản
            emp.FirstName = res.FirstName;
            emp.LastName = res.LastName;
            emp.Gender = ParseGender(res.Gender);
            emp.Dob = ParseDateHelper(res.DateOfBirth);
            emp.Email = res.Email;
            emp.PhoneNumber = res.PhoneNumber;
            emp.DeptId = deptId;
            emp.HireDate = DateOnly.FromDateTime(DateTime.Now);

            // 2. Địa chỉ
            emp.Address = !string.IsNullOrEmpty(res.CurrentAddress) ? res.CurrentAddress : res.PermanentAddress;
            emp.PermanentAddress = res.PermanentAddress; // Hộ khẩu thường trú
            emp.NativePlace = res.NativePlace; // Nguyên quán

            // 3. Giấy tờ & Nhân thân
            emp.CitizenIdNumber = res.CitizenIdNumber;
            emp.CitizenIdIssueDate = ParseDateHelper(res.CitizenIdIssueDate);
            emp.CitizenIdIssuePlace = res.CitizenIdIssuePlace;

            emp.Ethnicity = res.Ethnicity;
            emp.Religion = res.Religion;
            emp.HealthStatus = res.HealthStatus;

            // 4. Trình độ
            emp.EducationLevel = res.EducationLevel;
            emp.Major = res.Major;
            emp.TrainingType = res.TrainingType;

            // 5. Đảng / Đoàn
            emp.PartyEntryDate = ParseDateHelper(res.PartyEntryDate);
            emp.UnionEntryDate = ParseDateHelper(res.UnionEntryDate);

            return emp;
        }

        // Hàm phụ trợ: Xử lý ngày tháng an toàn
        private DateOnly? ParseDateHelper(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return null;
            // Thử parse các định dạng phổ biến
            string[] formats = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/yyyy", "yyyy" };
            if (DateOnly.TryParseExact(dateStr, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var result))
            {
                return result;
            }
            // Nếu chỉ có năm (ví dụ "1999") -> Mặc định lấy 01/01
            if (dateStr.Length == 4 && int.TryParse(dateStr, out int year))
            {
                return new DateOnly(year, 1, 1);
            }
            return null;
        }

        // Hàm phụ trợ: Xử lý giới tính
        private string? ParseGender(string? gender)
        {
            if (string.IsNullOrEmpty(gender)) return null;
            var g = gender.ToLower().Trim();
            if (g.Contains("nam") || g.Contains("male")) return "Male";
            if (g.Contains("nữ") || g.Contains("nu") || g.Contains("female")) return "Female";
            return null;
        }
        // --- Hàm phụ trợ để chuyển đổi String -> DateOnly (Vì Raw lưu string, Entity lưu DateOnly) ---
        private DateOnly? ParseStringToDateOnly(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return null;
            if (DateOnly.TryParse(dateStr, out var date))
            {
                return date;
            }
            // Fallback: Nếu format đặc biệt yyyy-MM-dd
            if (DateOnly.TryParseExact(dateStr, "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var dateExact))
            {
                return dateExact;
            }
            return null;
        }
    }
}
