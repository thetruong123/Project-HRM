using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Services;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private readonly IUserService _service;
        public UsersController(IUserService service)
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
            return Ok(user);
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

    }
}
