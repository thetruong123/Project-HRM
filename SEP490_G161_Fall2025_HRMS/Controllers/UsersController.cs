using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;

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
        [HttpGet]
        public async Task<IActionResult> Login(string username, string password)
        {
            if(username == null || password == null)
            {
                return BadRequest(MessageProvider.GetContent("MSG01"));
            }
            var user = _service.Login(username, password);
            if (user == null)
            {
                return Unauthorized(MessageProvider.GetContent("MSG02"));
            }
            UserDto userDto = new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Status = user.Status,
                CreatedAt = user.CreatedAt,
                RoleName = user.Roles.FirstOrDefault().Name
            };
            return Ok(userDto);
        }
        [HttpPost]
        public async Task<IActionResult> AddNewUser(string username, string password)
        {
            if (username == null || password == null)
            {
                return BadRequest(MessageProvider.GetContent("MSG01"));
            }
            try
            {
                _service.AddNewUser(username, password);
                return Ok(MessageProvider.GetContent("MSG03"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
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
