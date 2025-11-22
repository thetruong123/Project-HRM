using Microsoft.EntityFrameworkCore;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Models;

namespace SEP490_G161_Fall2025_HRMS.Repositories
{
	public class HolidaysRepository : IHolidaysRepository
	{
		private readonly HrmContext _context;

		public HolidaysRepository(HrmContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<Holidays>> GetAllAsync()
		{
			return await _context.Holidays
				.OrderBy(x => x.Date)
				.ToListAsync();
		}

		public async Task<Holidays?> GetByIdAsync(int id)
		{
			return await _context.Holidays.FindAsync(id);
		}

		public async Task<Holidays?> GetByDateAsync(DateOnly date)
		{
			return await _context.Holidays
				.FirstOrDefaultAsync(x => x.Date == date);
		}

		public async Task<bool> ExistsByDateAsync(DateOnly date)
		{
			return await _context.Holidays.AnyAsync(x => x.Date == date);
		}

		public async Task<Holidays> AddAsync(Holidays entity)
		{
			_context.Holidays.Add(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task UpdateAsync(Holidays entity)
		{
			_context.Holidays.Update(entity);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(Holidays entity)
		{
			_context.Holidays.Remove(entity);
			await _context.SaveChangesAsync();
		}
	}
}
