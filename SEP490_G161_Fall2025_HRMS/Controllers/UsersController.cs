using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using System.Security.Claims;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _service;
        
        public UsersController(IUserRepository service)
        {
            _service = service;
        }
        [HttpPost("login")]
      
        public async Task<IActionResult> Login([FromForm] string email, [FromForm] string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return BadRequest(MessageProvider.GetContent("MSG01"));
            }

            var user = await _service.Login(email, password);
            if (user == null)
            {
                return Unauthorized(MessageProvider.GetContent("MSG02"));
            }

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email ?? ""),
                    new Claim(ClaimTypes.Role, user.Roles.FirstOrDefault()?.Name ?? "")
                };
            if (user.Groups != null && user.Groups.Any())
            {
                foreach (var g in user.Groups)
                    claims.Add(new Claim("Group", g.Name));
            }
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
             await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

             return Ok(new UserDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    RoleName = user.Roles.FirstOrDefault()?.Name ?? "",
                    GroupName = user.Groups.FirstOrDefault()?.Name ?? "",
                    CreatedAt = user.CreatedAt,
                    Status = user.Status                
                });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = MessageProvider.GetContent("MSG09") });
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("add-new-user")]
        public async Task<IActionResult> AddNewUser(string username, string password,string email = null)
        {
            if (username == null || password == null)
            {
                return BadRequest(MessageProvider.GetContent("MSG01"));
            }
            try
            {
                await _service.AddNewUser(username, password,email);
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
                return Ok(MessageProvider.GetContent("MSG08",userId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
