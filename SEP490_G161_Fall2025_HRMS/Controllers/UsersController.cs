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
    public class UsersController : Controller
    {
        private readonly IUserRepository _service;
        public UsersController(IUserRepository service)
        {
            _service = service;
        }
        [HttpGet("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            if(email == null || password == null)
            {
                return BadRequest(MessageProvider.GetContent("MSG01"));
            }
            var user = _service.Login(email, password);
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

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);
            
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddHours(2)
                });

            return Ok();
        }
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = MessageProvider.GetContent("MSG09") });
        }        
        [HttpPost("add-new-user")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNewUser(string username, string password,string email = null)
        {
            if (username == null || password == null)
            {
                return BadRequest(MessageProvider.GetContent("MSG01"));
            }
            try
            {
                _service.AddNewUser(username, password,email);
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
                _service.SetRole(userId, roleId);
                return Ok(MessageProvider.GetContent("MSG08"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
