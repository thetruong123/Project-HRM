using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Interfaces.Repositories
{
	public interface IHolidaysRepository
	{
		Task<IEnumerable<Holidays>> GetAllAsync();
		Task<Holidays?> GetByIdAsync(int id);
		Task<Holidays?> GetByDateAsync(DateOnly date);
		Task<bool> ExistsByDateAsync(DateOnly date);
		Task<Holidays> AddAsync(Holidays entity);
		Task UpdateAsync(Holidays entity);
		Task DeleteAsync(Holidays entity);
	}
}
