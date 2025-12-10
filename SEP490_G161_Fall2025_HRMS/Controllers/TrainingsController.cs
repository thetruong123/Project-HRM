using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;
using SEP490_G161_Fall2025_HRMS.Repositories;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingsController : ControllerBase
    {
        private readonly ITrainingRepository _repo;

        public TrainingsController(ITrainingRepository repo)
        {
            _repo = repo;
        }

        // ==========================================
        // 1. QUẢN LÝ KHÓA ĐÀO TẠO (TRAINING CRUD)
        // ==========================================

        // GET: api/trainings?keyword=...&status=upcoming
        [HttpGet]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> GetTrainings([FromQuery] string? keyword, [FromQuery] string? status)
        {
            var result = await _repo.GetTrainingsAsync(keyword, status);
            return Ok(result);
        }

        // GET: api/trainings/5
        [HttpGet("{id}")]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> GetTraining(int id)
        {
            var training = await _repo.GetTrainingByIdAsync(id);
            if (training == null) return NotFound(new { message = MessageProvider.GetContent("MSG055") });
            return Ok(training);
        }

        // POST: api/trainings
        [HttpPost]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> CreateTraining([FromBody] Training training)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                await _repo.AddTrainingAsync(training);
                return Ok(new { message = MessageProvider.GetContent("MSg159"), data = training });
            }
            catch (ArgumentException ex) // Lỗi validate ngày tháng (Start > End)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi server: " + ex.Message });
            }
        }

        // PUT: api/trainings/5
        [HttpPut("{id}")]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> UpdateTraining(int id, [FromBody] Training training)
        {
            if (id != training.TrainingId) return BadRequest(new { message = "ID không khớp." });

            try
            {
                await _repo.UpdateTrainingAsync(training);
                return Ok(new { message = MessageProvider.GetContent("MSG115") });
            }
            catch (ArgumentException ex) // Lỗi validate ngày
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi server: " + ex.Message });
            }
        }

        // DELETE: api/trainings/5
        [HttpDelete("{id}")]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> DeleteTraining(int id)
        {
            try
            {
                await _repo.DeleteTrainingAsync(id);
                return Ok(new { message = MessageProvider.GetContent("MSG115") });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = MessageProvider.GetContent("MSG055") });
            }
            catch (InvalidOperationException ex) // Lỗi ràng buộc: Khóa học đã có người tham gia
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ==========================================
        // 2. QUẢN LÝ HỌC VIÊN (PARTICIPANTS)
        // ==========================================
       
        // GET: api/trainings/5/participants
        [HttpGet("{id}/participants")]
            [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> GetParticipants(int id)
        {
            var list = await _repo.GetParticipantsByTrainingId(id);
            return Ok(list);
        }

        // POST: api/trainings/5/participants
        // Body: [ "guid-1", "guid-2" ]
        [HttpPost("{id}/participants")]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> AddParticipants(int id, [FromBody] List<Guid> empIds)
        {
            try
            {
                await _repo.AddParticipantsAsync(id, empIds);
                return Ok(new { message = MessageProvider.GetContent("MSG115") });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // PUT: api/trainings/participants/result
        // Body: { "TrainingId": 1, "EmpId": "...", "Score": 8.5, "Status": "Passed" }
        [HttpPut("participants/result")]
        [Authorize(Policy = "Per-Trainings-Manage")]
        public async Task<IActionResult> UpdateResult([FromBody] UpdateResultDto dto)
        {
            try
            {
                await _repo.UpdateParticipantResultAsync(dto.TrainingId, dto.EmpId, dto.Score, dto.Status);
                return Ok(new { message = MessageProvider.GetContent("MSG115") });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex) // Lỗi điểm số < 0 hoặc > 10
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/trainings/5/participants/guid-emp-id
        [HttpDelete("{trainingId}/participants/{empId}")]
        [Authorize(Policy = " Per-Trainings-Manage")]
        public async Task<IActionResult> RemoveParticipant(int trainingId, Guid empId)
        {
            await _repo.RemoveParticipantAsync(trainingId, empId);
            return Ok(new { message = MessageProvider.GetContent("MSG115") });
        }

        [HttpGet("mine")]
        [Authorize]
        public async Task<IActionResult> GetMyTrainings([FromQuery] Guid empId)
        {
            // API chỉ việc nhận ID và gọi Repo, không cần bóc tách Token nữa
            if (empId == Guid.Empty)
            {
                return BadRequest(new { message = MessageProvider.GetContent("MSG030") });
            }

            var list = await _repo.GetTrainingsByEmpIdAsync(empId);
            return Ok(list);
        }
    }

    // DTO đơn giản để nhận dữ liệu update điểm
    public class UpdateResultDto
    {
        public int TrainingId { get; set; }
        public Guid EmpId { get; set; }
        public decimal? Score { get; set; }
        public string? Status { get; set; } // Có thể null để hệ thống tự tính
    }
}