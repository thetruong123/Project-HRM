using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Services;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _service;
        private readonly IConfiguration _config;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IAuditLogService _log;
        public UsersController(IUserRepository service, IConfiguration config, IEmployeeRepository employeeRepository, IAuditLogService auditLogService)
        {
            _service = service;
            _config = config;
            _employeeRepo = employeeRepository;
            _log = auditLogService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] string email, [FromForm] string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return BadRequest(MessageProvider.GetContent("MSG01"));

            var user = await _service.Login(email, password);
            if (user == null)
                return Unauthorized(MessageProvider.GetContent("MSG02"));

            // Lấy thông tin employee (nếu có)
            var emp = await _employeeRepo.GetEmployeeByUserId(user.UserId);

            // 🔹 Tạo danh sách claim cho JWT
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email ?? "")
            };

            // 🔹 Thêm claim EmpId nếu employee tồn tại
            if (emp != null)
                claims.Add(new Claim("EmpId", emp.EmpId.ToString()));

            // 🔹 Thêm role claim, loại bỏ trùng lặp
            var roles = user.Roles?.Select(r => r.Name).Distinct().ToList() ?? new List<string>();
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            // 🔹 Thêm permission claim, loại bỏ trùng lặp
            var permissions = user.Roles?
                .SelectMany(r => r.Permissions)
                .Select(p => $"Perm-{p.Resource.ResourceName}-{p.Action}")
                .Distinct()
                .ToList() ?? new List<string>();

            foreach (var perm in permissions)
                claims.Add(new Claim("Permission", perm));

            // 🔹 Sinh JWT token kèm claims
            var token = JwtTokenHelper.GenerateJwtToken(user, _config, claims);

            var userDto = new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                RoleName = roles.Any() ? string.Join(",", roles) : "Employee",
                CreatedAt = user.CreatedAt,
                Status = user.Status,
                EmpId = emp?.EmpId
            };
            await _log.LogAsync(
                action: "Login",
                tableName: "User",
                entityId: user.UserId.ToString(),
                newData: new { Status = "Success", Message = "Đăng nhập thành công" }, // Ghi chú thêm
                specificUserId: user.UserId // Truyền ID vì lúc này chưa có Token
            );
            return Ok(new
            {
                Token = token,
                User = userDto
            });
        }


        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            // Với JWT, logout chỉ cần client xóa token, server không lưu session
            return Ok(new { message = MessageProvider.GetContent("MSG09") });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("add-new-user")]
        public async Task<IActionResult> AddNewUser(string username, string password, string email = null)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return BadRequest(MessageProvider.GetContent("MSG01"));

            try
            {
                await _service.AddNewUser(username, password, email);
                return Ok(MessageProvider.GetContent("MSG03"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("SetRole")]
        public async Task<IActionResult> SetRole(int userId, int roleId)
        {
            try
            {
                await _service.SetRole(userId, roleId);
                return Ok(MessageProvider.GetContent("MSG08", userId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers(
            [FromQuery] string? keyword,
            [FromQuery] int? deptId,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _service.GetUsersAdvancedAsync(keyword, deptId, pageIndex, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("reset-password/{userId}")]
        public async Task<IActionResult> ResetPassword([FromRoute] int userId)
        {
            try
            {
                await _service.ResetPasswordAsync(userId);

                return Ok(new
                {
                    success = true,
                    message = "Đặt lại mật khẩu thành công!" // Bạn tự định nghĩa mã này nhé, ví dụ: "Mật khẩu đã được đặt lại thành User123?"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("disable-user/{userId}")]
        public async Task<IActionResult> DisableUser([FromRoute] int userId)
        {
            var result = await _service.DisableUserById(userId);

            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = result.Message
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Message
            });
        }

        [HttpPost("active-user/{userId}")]
        public async Task<IActionResult> ActiveUser([FromRoute] int userId)
        {
            var result = await _service.ActiveUserById(userId);

            if (result.Success)
            {
                return Ok(new
                {
                    success = true,
                    message = result.Message
                });
            }

            return BadRequest(new
            {
                success = false,
                message = result.Message
            });
        }

        //[Authorize]
        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            // Validate cơ bản
            if (string.IsNullOrEmpty(dto.CurrentPassword) || string.IsNullOrEmpty(dto.NewPassword))
            {
                return BadRequest(new { success = false, message = MessageProvider.GetContent("MSG151") });
            }

            if (dto.CurrentPassword == dto.NewPassword)
            {
                return BadRequest(new { success = false, message = MessageProvider.GetContent("MSG152") });
            }

            try
            {
                await _service.ChangePassword(dto.UserId, dto.CurrentPassword, dto.NewPassword);

                // QUAN TRỌNG: Trả về object JSON có thuộc tính success = true
                return Ok(new { success = true, message = MessageProvider.GetContent("MSG153") });
            }
            catch (Exception ex)
            {
                // Trả về object JSON có message lỗi
                return BadRequest(new { success = false, message = ex.Message });
            }
        }



        
    }
}
