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
    public class AttendancesController : ControllerBase
    {
        private readonly IAttendanceRepository _repo;

        public AttendancesController(IAttendanceRepository repo)
        {
            _repo = repo;
        }
        [HttpPost]
        public async Task<IActionResult> AddWorkUnit([FromBody]AddWorkUnitDtoDto dto)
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
            var result = await _repo.AddWorkUnits(dto.CheckedId, dto.AttId, dto.WorkUnits, dto.Reason);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateWorkUnit([FromBody] UpdateWorkUnitDtoDto dto)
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
            var result = await _repo.UpdateWorkUnits(dto.CheckedId, dto.AttId, dto.WorkUnits, dto.Reason);
            return Ok(result);
        }
    }
}
