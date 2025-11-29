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

                // Ánh xạ dữ liệu từ GeminiEmployeeResult sang EmployeeDto
                var employeeDto = MapGeminiResultToEmployeeDto(geminiResult, deptId);

                // Mapping từ EmployeeDto sang Employee entity (để gọi Repository)
                var employeeEntity = MapEmployeeDtoToEmployeeEntity(employeeDto);

                //// Gọi Repository để thêm nhân viên vào database
                //await _employeeRepository.AddNewEmp(employeeEntity);
                var data = await _employeeRepository.AddNewEmployeeRaw(employeeEntity);
                /*return Ok(employeeDto);*/ // Trả về DTO của nhân viên đã được thêm (hoặc một DTO phản hồi khác)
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
        [HttpGet("get-emp-raw/{id}")]
        public async Task<IActionResult> GetEmpRawById(int id)
        {
            var result = await _employeeRepository.GetEmployeeRawById(id);
            return Ok(result);
        }
        [HttpPost("add-emp-from-raw")]
        public async Task<IActionResult> AddEmpFromRaw(int empRawId)
        {
            var empRaw = await _employeeRepository.GetEmployeeRawById(empRawId);
            if (empRaw == null)
            {
                return NotFound($"EmployeeRaw with ID {empRawId} not found.");
            }
            var employeeEntity = new Employee
            {
                FirstName = empRaw.FirstName,
                LastName = empRaw.LastName,
                CitizenIdNumber = empRaw.CitizenIdNumber,
                Dob = empRaw.Dob,
                Address = empRaw.Address,
                Gender = empRaw.Gender,
                Email = empRaw.Email,
                PhoneNumber = empRaw.PhoneNumber,
                DeptId = empRaw.DeptId,
            };
            try
            {
                await _employeeRepository.AddNewEmp(employeeEntity);
                await _employeeRepository.DeleteEmpRaw(empRawId);
                return Ok(employeeEntity);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("update-emp-raw")]
        public async Task<IActionResult> UpdateEmpRaw([FromBody] EmployeeRaw emp)
        {
            var result = await _employeeRepository.UpdateEmpRaw(emp);
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }
        [HttpDelete("reject-emp-raw/{id}")]
        public async Task<IActionResult> RejectEmpRaw(int id)
        {
            await _employeeRepository.DeleteEmpRaw(id);
            return Ok();
        }
        private EmployeeDto MapGeminiResultToEmployeeDto(GeminiEmployeeResult geminiResult, int deptId)
        {
            // Xử lý FirstName và LastName từ FullName
            var firstName = geminiResult.FirstName;
            var lastName = geminiResult.LastName;
            var address = geminiResult.Address;

            // Xử lý DateOfBirth
            DateOnly? dob = null;
            if (!string.IsNullOrEmpty(geminiResult.DateOfBirth))
            {
                if (DateOnly.TryParseExact(geminiResult.DateOfBirth, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateOnly parsedDob))
                {
                    dob = parsedDob;
                }
                else
                {
                    _logger.LogWarning($"Could not parse DateOfBirth: {geminiResult.DateOfBirth}");
                }
            }

            // Xử lý Gender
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

            // ✅ Xử lý CitizenIdNumber (dạng string, giữ nguyên 0 đầu)
            string? citizenIdNumber = null;
            if (!string.IsNullOrEmpty(geminiResult.CitizenIdNumber))
            {
                // Loại bỏ ký tự không phải số
                citizenIdNumber = Regex.Replace(geminiResult.CitizenIdNumber, @"\D", "");

                if (string.IsNullOrWhiteSpace(citizenIdNumber))
                {
                    _logger.LogWarning($"Invalid CitizenIdNumber: {geminiResult.CitizenIdNumber}");
                    citizenIdNumber = null;
                }
            }

            return new EmployeeDto
            {
                FirstName = firstName,
                LastName = lastName,
                Dob = dob,
                Gender = gender,
                Address = address,
                DeptId = deptId,
                CitizenIdNumber = citizenIdNumber, // ✅ giờ là string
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
                Address = dto.Address,
                Gender = dto.Gender,
                DeptId = dto.DeptId,
                HireDate = dto.HireDate ?? DateOnly.FromDateTime(DateTime.Now), // Default HireDate nếu không có
                // Các trường khác của Employee entity (EmpId, UserId, EmpNo, Status)
                // sẽ được tạo/cập nhật trong Repository của bạn như bạn đã thiết kế.
            };
        }
    }
}
