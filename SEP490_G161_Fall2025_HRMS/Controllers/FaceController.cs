using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

            public FaceController(IEmployeeRepository repo, IWebHostEnvironment env, IAttendanceRepository attendanceRepo)
            {
                _repo = repo;
                _env = env;
                _attendanceRepo = attendanceRepo;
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

                    OperationResult verified = await _repo.VerifyFaceAsync(req.EmpNo, filePath);
                    if (!verified.Success)
                        return BadRequest(verified); // Face not matched

                    var (empNo, time) = await _attendanceRepo.CheckIn(req.EmpNo);

                    return Ok(new
                    {
                        Success = true,
                        message = MessageProvider.GetContent("MSG42", empNo, time)
                    });
                }
                catch (Exception ex)
                {
                return Ok(new
                {
                    Success = false,
                    message = ex.Message
                });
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

                    OperationResult verified = await _repo.VerifyFaceAsync(req.EmpNo, filePath);
                    if (!verified.Success)
                        return BadRequest(verified); // Face not matched

                    var (empNo, time,totalHours) = await _attendanceRepo.CheckOut(req.EmpNo);

                    return Ok(new
                    {
                        Success = true,
                        message = MessageProvider.GetContent("MSG43", empNo, time, totalHours)
                    });
                }
                catch (Exception ex)
                {
                return Ok(new
                {
                    Success = false,
                    message = ex.Message
                });
            }
                finally
                {
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
            }

            [HttpPost("register")]
            [Consumes("multipart/form-data")]
            [Authorize(Policy = "Per-Face-Create")]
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

                var result = await _repo.UploadAndRegisterFaceAsync(req.EmpNo, req.Image);

                if (!result.Success)
                    return BadRequest(result);

                return Ok(result);
            }
        }
}
