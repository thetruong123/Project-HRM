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
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var noti = await _repo.GetByIdAsync(id);
            if (noti == null) return NotFound();
            return Ok(noti);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddNotificationDto notificationDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Map DTO to entity
            var notification = new Notifications
            {
                SenderId = notificationDto.SenderId,
                ReceiverId = notificationDto.ReceiverId,
                DeptId = notificationDto.DeptId,
                Content = notificationDto.Content,
                Description = notificationDto.Description,
                StartDate = notificationDto.StartDate,
                EndDate = notificationDto.EndDate,
                Prority = notificationDto.Prority,
                CreateAt = DateTime.UtcNow
            };

            var created = await _repo.AddAsync(notification);

            // Optionally map entity back to DTO if AddAsync returns the entity
            var resultDto = new AddNotificationDto
            {
                SenderId = created.SenderId,
                ReceiverId = created.ReceiverId,
                DeptId = created.DeptId,
                Content = created.Content,
                Description = created.Description,
                StartDate = created.StartDate,
                EndDate = created.EndDate,
                Prority = created.Prority,
                CreateAt = created.CreateAt,
                UpdateAt = created.UpdateAt
            };

            return Ok(resultDto);
        }


        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Notifications notification)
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

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.DeleteAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Notification deleted successfully" });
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

    }
}
