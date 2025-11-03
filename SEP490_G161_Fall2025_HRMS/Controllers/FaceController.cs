using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;



namespace SEP490_G161_Fall2025_HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FaceController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FaceController> _logger;

        public FaceController(IEmployeeRepository repo, IWebHostEnvironment env, IAttendanceRepository attendanceRepo, ILogger<FaceController> logger)
        {
            _repo = repo;
            _env = env;
            _attendanceRepo = attendanceRepo;
            _logger = logger;
          _logger = logger;
        }
        [HttpPost("check-in")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckIn([FromForm] FaceVerifyRequest req)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }

            string filePath = Path.Combine(_env.ContentRootPath, "temp", $"{Guid.NewGuid()}.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await req.Image.CopyToAsync(stream);

                bool verified = await _repo.VerifyFaceAsync(req.EmpNo, filePath);
                if (!verified)
                    return BadRequest(MessageProvider.GetContent("MSG41")); // Face not matched

                var (empNo, time) = await _attendanceRepo.CheckIn(req.EmpNo);

                return Ok(new
                {
                    message = MessageProvider.GetContent("MSG42",empNo,time)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            finally
            {
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }
        }
        [HttpPost("check-out")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CheckOut([FromForm] FaceVerifyRequest req)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);
                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }

            string filePath = Path.Combine(_env.ContentRootPath, "temp", $"{Guid.NewGuid()}.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await req.Image.CopyToAsync(stream);

                bool verified = await _repo.VerifyFaceAsync(req.EmpNo, filePath);
                if (!verified)
                    return BadRequest(MessageProvider.GetContent("MSG41")); // Face not matched

                var (empNo, time) = await _attendanceRepo.CheckOut(req.EmpNo);

                return Ok(new
                {
                    message = MessageProvider.GetContent("MSG43", empNo, time)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            finally
            {
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RegisterFace([FromForm] FaceVerifyRequest req)
        {
            if (!ModelState.IsValid)
            {
                var invalidFields = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => x.Key)
                    .ToList();
                string fields = string.Join(", ", invalidFields);

                return BadRequest(MessageProvider.GetContent("MSG30", fields));
            }

            var filePath = Path.Combine(_env.ContentRootPath, "temp", $"{Guid.NewGuid()}.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            using (var stream = new FileStream(filePath, FileMode.Create))
                await req.Image.CopyToAsync(stream);

            bool ok = await _repo.RegisterFaceAsync(req.EmpNo, filePath);

            System.IO.File.Delete(filePath); // dọn file tạm
            return Ok(new { success = ok });
        }

    }
}
