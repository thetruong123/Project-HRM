using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationsRepository _repo;

        public NotificationsController(INotificationsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("list")]
        [Authorize(Policy = "Per-Notifications-Create")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid? empId, int id)
        {
            // Try to get current user's EmpId from claims (if the caller is authenticated)
       

            var noti = await _repo.GetDetailViewAsync(id, empId);
            if (noti == null) return NotFound();
            return Ok(noti);
        }

        [HttpPost("add")]
        [Authorize(Policy = "Per-Notifications-Create")]
        public async Task<IActionResult> Add([FromBody] AddNotificationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _repo.AddAsync(dto);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpPut("update/{id}")]
        [Authorize(Policy = "Per-Notifications-Update")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateNotificationDto notification)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await _repo.UpdateAsync(id, notification);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        [HttpGet("UnreadCompany")]
        public async Task<IActionResult> GetUnreadCompany()
        {
            var unreadNotifications = await _repo.GetUnreadCompanyAsync();
            return Ok(unreadNotifications);
        }

        [HttpPut("delete/{id}")]
        [Authorize(Policy = "Per-Notifications-Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.DeleteAsync(id);
            if (!result) return NotFound();
           
            return NoContent();
        }
        [HttpGet("Unread/{empId}")]
        public async Task<IActionResult> GetUnreadCount(Guid empId)
        {
            var count = await _repo.GetUnreadCountAsync(empId);
            return Ok(count);
        }

        [HttpGet("ForUser/{empId}")]
        public async Task<IActionResult> GetNotificationsForUser(Guid empId)
        {
            var notifications = await _repo.GetNotificationsForUserAsync(empId);
            return Ok(notifications);
        }

        [HttpPut("MarkRead/{receiverId}/{notiId}")]
        public async Task<IActionResult> MarkAsRead(Guid receiverId, int notiId)
        {
            var record = await _repo.MarkAsReadAsync(receiverId, notiId);
            if (record == null) return NotFound();
            return NoContent();
        }

        [HttpGet("BySender/{senderId}")]
        public async Task<IActionResult> GetBySender(Guid senderId)
        {
            var list = await _repo.GetBySenderIdAsync(senderId);
            return Ok(list);
        }

    }
}
