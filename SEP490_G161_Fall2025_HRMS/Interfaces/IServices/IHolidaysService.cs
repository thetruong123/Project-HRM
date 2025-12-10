using SEP490_G161_Fall2025_HRMS.Dtos;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Services
{
	public interface IHolidaysService
	{
		Task<IEnumerable<HolidaysDto>> GetAllAsync();
		Task<HolidaysDto?> GetByIdAsync(int id);
		Task<HolidaysDto> CreateAsync(HolidaysCreateDto dto);
		Task<bool> UpdateAsync(int id, HolidaysUpdateDto dto);
		Task<bool> DeleteAsync(int id);
		Task<(int imported, int skipped)> ImportFromJsonFileAsync(string filePath);
	}
}
