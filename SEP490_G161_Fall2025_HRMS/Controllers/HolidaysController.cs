using Microsoft.AspNetCore.Mvc;
using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Interfaces.Services;
using SEP490_G161_Fall2025_HRMS.Services;

namespace SEP490_G161_Fall2025_HRMS.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class HolidaysController : ControllerBase
	{
		private readonly IHolidaysService _service;

		public HolidaysController(IHolidaysService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var item = await _service.GetByIdAsync(id);
			return item == null ? NotFound() : Ok(item);
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] HolidaysCreateDto dto)
		{
			try
			{
				var created = await _service.CreateAsync(dto);
				return CreatedAtAction(nameof(GetById), new { id = created.HolidaysId }, created);
			}
			catch (Exception ex) { return BadRequest(ex.Message); }
		}

		[HttpPut("{id:int}")]
		public async Task<IActionResult> Update(int id, [FromBody] HolidaysUpdateDto dto)
		{
			try
			{
				var ok = await _service.UpdateAsync(id, dto);
				return ok ? NoContent() : NotFound();
			}
			catch (Exception ex) { return BadRequest(ex.Message); }
		}

		[HttpDelete("{id:int}")]
		public async Task<IActionResult> Delete(int id)
		{
			var ok = await _service.DeleteAsync(id);
			return ok ? NoContent() : NotFound();
		}

		[HttpPost("import")]
		public async Task<IActionResult> Import()
		{
			string filePath = Path.Combine(AppContext.BaseDirectory, "Resources", "holidays.json");
			try
			{
				var (imported, skipped) = await _service.ImportFromJsonFileAsync(filePath);
				return Ok(new { imported, skipped });
			}
			catch (FileNotFoundException) { return NotFound("Không tìm thấy file holidays.json."); }
			catch (Exception ex) { return BadRequest(ex.Message); }
		}
	}
}
