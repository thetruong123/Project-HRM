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
                _logger.LogWarning("Không có file được tải lên.");
                return BadRequest("Vui lòng tải lên một file sơ yếu lý lịch.");
            }

            // Kiểm tra định dạng file
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                _logger.LogWarning($"Định dạng file không hợp lệ: {fileExtension}");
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

                _logger.LogInformation($"Processing resume file: {file.FileName} for DeptId: {deptId}");

                // Gửi file đến Gemini để trích xuất thông tin
                var geminiResult = await _geminiDocumentService.ProcessResumeAsync(fileBytes, file.FileName);

                if (geminiResult == null)
                {
                    _logger.LogError("Gemini Document Service không trả về kết quả.");
                    return StatusCode(StatusCodes.Status500InternalServerError, "Không thể trích xuất thông tin từ sơ yếu lý lịch.");
                }

                _logger.LogInformation($"Gemini extracted data: {JsonSerializer.Serialize(geminiResult)}");

                // Ánh xạ dữ liệu từ GeminiEmployeeResult sang EmployeeDto
                var employeeDto = MapGeminiResultToEmployeeDto(geminiResult, deptId);

                // Mapping từ EmployeeDto sang Employee entity (để gọi Repository)
                var employeeEntity = MapEmployeeDtoToEmployeeEntity(employeeDto);

                // Gọi Repository để thêm nhân viên vào database
                await _employeeRepository.AddNewEmp(employeeEntity);

                _logger.LogInformation($"Successfully added new employee with EmpNo: {employeeEntity.EmpNo}");
                return Ok(employeeDto); // Trả về DTO của nhân viên đã được thêm (hoặc một DTO phản hồi khác)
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
        private EmployeeDto MapGeminiResultToEmployeeDto(GeminiEmployeeResult geminiResult, int deptId)
        {
            // Xử lý FirstName và LastName từ FullName
            string? firstName = null;
            string? lastName = null;
            if (!string.IsNullOrEmpty(geminiResult.FullName))
            {
                var nameParts = geminiResult.FullName.Trim().Split(' ');
                if (nameParts.Length > 1)
                {
                    firstName = string.Join(" ", nameParts.Take(nameParts.Length - 1)); // Lấy tất cả trừ phần tử cuối cùng
                    lastName = nameParts.Last(); // Phần tử cuối cùng là họ
                }
                else
                {
                    firstName = geminiResult.FullName; // Nếu chỉ có một phần, coi là tên
                    lastName = geminiResult.FullName; // Hoặc bạn có thể để null/empty tùy quy tắc
                }
            }


            // Xử lý DateOfBirth
            DateOnly? dob = null;
            if (!string.IsNullOrEmpty(geminiResult.DateOfBirth))
            {
                // Thử parse các định dạng YYYY-MM-DD
                if (DateOnly.TryParseExact(geminiResult.DateOfBirth, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateOnly parsedDob))
                {
                    dob = parsedDob;
                }
                else
                {
                    _logger.LogWarning($"Could not parse DateOfBirth: {geminiResult.DateOfBirth}");
                }
            }

            // Xử lý Gender để phù hợp với regex "Male|Female" của EmployeeDto
            string? gender = null;
            if (!string.IsNullOrEmpty(geminiResult.Gender))
            {
                var lowerGender = geminiResult.Gender.ToLowerInvariant();
                if (lowerGender.Contains("nam") || lowerGender.Contains("male"))
                {
                    gender = "Male";
                }
                else if (lowerGender.Contains("nữ") || lowerGender.Contains("nu") || lowerGender.Contains("female"))
                {
                    gender = "Female";
                }
                else
                {
                    _logger.LogWarning($"Unrecognized gender value: {geminiResult.Gender}. Setting to null.");
                }
            }
            int? citizenIdNumber = null;
            if (!string.IsNullOrEmpty(geminiResult.CitizenIdNumber))
            {
                // Loại bỏ khoảng trắng và các ký tự không phải số
                string cleanedCitizenId = Regex.Replace(geminiResult.CitizenIdNumber, @"\D", "");
                if (int.TryParse(cleanedCitizenId, out int parsedCitizenId))
                {
                    citizenIdNumber = parsedCitizenId;
                }
                else
                {
                    _logger.LogWarning($"Could not parse CitizenIdNumber: {geminiResult.CitizenIdNumber} to int.");
                }
            }

            return new EmployeeDto
            {
                FirstName = firstName,
                LastName = lastName,
                Dob = dob,
                Gender = gender,
                DeptId = deptId,
                CitizenIdNumber = citizenIdNumber,
                HireDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }

        // Hàm để ánh xạ EmployeeDto sang Employee entity
        // Đây là một ví dụ đơn giản, bạn có thể cần điều chỉnh
        private Employee MapEmployeeDtoToEmployeeEntity(EmployeeDto dto)
        {
            return new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CitizenIdNumber = dto.CitizenIdNumber,
                Dob = dto.Dob,
                Gender = dto.Gender,
                DeptId = dto.DeptId,
                HireDate = dto.HireDate ?? DateOnly.FromDateTime(DateTime.Now), // Default HireDate nếu không có
                // Các trường khác của Employee entity (EmpId, UserId, EmpNo, Status)
                // sẽ được tạo/cập nhật trong Repository của bạn như bạn đã thiết kế.
            };
        }
    }
}
