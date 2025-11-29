using SEP490_G161_Fall2025_HRMS.Dtos;
using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Interfaces.Services;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SEP490_G161_Fall2025_HRMS.Services
{
	public class HolidaysService : IHolidaysService
	{
		private readonly IHolidaysRepository _repo;

		public HolidaysService(IHolidaysRepository repo)
		{
			_repo = repo;
		}

		public async Task<IEnumerable<HolidaysDto>> GetAllAsync()
		{
			var list = await _repo.GetAllAsync();
			return list.Select(MapToDto);
		}

		public async Task<HolidaysDto?> GetByIdAsync(int id)
		{
			var item = await _repo.GetByIdAsync(id);
			return item == null ? null : MapToDto(item);
		}

        public async Task<HolidaysDto> CreateAsync(HolidaysCreateDto dto)
        {
            if (await _repo.ExistsByDateAsync(dto.Date))
                throw new InvalidOperationException(MessageProvider.GetContent("MSG109")); // thay cho hardcode

            var entity = new Holidays
            {
                Name = dto.Name,
                Date = dto.Date,
                Description = dto.Description
            };
            var result = await _repo.AddAsync(entity);
            return MapToDto(result);
        }

        public async Task<bool> UpdateAsync(int id, HolidaysUpdateDto dto)
		{
			var existing = await _repo.GetByIdAsync(id);
			if (existing == null) return false;

			var duplicate = await _repo.GetByDateAsync(dto.Date);
			if (duplicate != null && duplicate.HolidaysId != id)
                throw new InvalidOperationException(MessageProvider.GetContent("MSG110"));

            existing.Name = dto.Name;
			existing.Date = dto.Date;
			existing.Description = dto.Description;

			await _repo.UpdateAsync(existing);
			return true;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var existing = await _repo.GetByIdAsync(id);
			if (existing == null) return false;
			await _repo.DeleteAsync(existing);
			return true;
		}

		public async Task<(int imported, int skipped)> ImportFromJsonFileAsync(string filePath)
		{
			if (!File.Exists(filePath))
				throw new FileNotFoundException(MessageProvider.GetContent("MSG108"), filePath);

			var json = await File.ReadAllTextAsync(filePath);
			var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			var data = JsonSerializer.Deserialize<CalendarificRoot>(json, options);

			if (data?.Response?.Holidays == null) return (0, 0);

			int imported = 0, skipped = 0;
			foreach (var item in data.Response.Holidays)
			{
				// Chỉ lấy National holiday và public sector holiday (từ primary_type hoặc type[])
				bool isNationalOrPublic =
					(!string.IsNullOrWhiteSpace(item.PrimaryType) &&
					(item.PrimaryType.Equals("National holiday", StringComparison.OrdinalIgnoreCase)
					|| item.PrimaryType.Equals("Public Sector Holiday", StringComparison.OrdinalIgnoreCase)))
					|| (item.Type != null && item.Type.Any(t =>
						t.Equals("National holiday", StringComparison.OrdinalIgnoreCase) ||
						t.Equals("Public Sector Holiday", StringComparison.OrdinalIgnoreCase)));

				if (!isNationalOrPublic)
					continue;

				if (!DateTime.TryParse(item.Date?.Iso, out var parsed)) continue;
				var date = DateOnly.FromDateTime(parsed);

				if (await _repo.ExistsByDateAsync(date))
				{
					skipped++;
					continue;
				}

				var holiday = new Holidays
				{
					Name = item.Name ?? string.Empty,
					Date = date,
					Description = item.Description
				};
				await _repo.AddAsync(holiday);
				imported++;
			}
			return (imported, skipped);
		}

		private static HolidaysDto MapToDto(Holidays h) => new()
		{
			HolidaysId = h.HolidaysId,
			Name = h.Name,
			Date = h.Date,
			Description = h.Description
		};

		// ==========================================================
		// JSON mapping classes
		// ==========================================================
		private class CalendarificRoot
		{
			public Meta? Meta { get; set; }
			public CalendarResponse? Response { get; set; }
		}

		private class Meta
		{
			public int Code { get; set; }
		}

		private class CalendarResponse
		{
			[JsonPropertyName("holidays")]
			public List<CalendarHoliday>? Holidays { get; set; }
		}

		private class CalendarHoliday
		{
			[JsonPropertyName("name")]
			public string? Name { get; set; }

			[JsonPropertyName("description")]
			public string? Description { get; set; }

			[JsonPropertyName("primary_type")]
			public string? PrimaryType { get; set; }

			[JsonPropertyName("type")]
			public List<string>? Type { get; set; }

			[JsonPropertyName("date")]
			public CalendarDate Date { get; set; } = new();
		}

		private class CalendarDate
		{
			[JsonPropertyName("iso")]
			public string? Iso { get; set; }

			[JsonPropertyName("datetime")]
			public CalendarDateTime? Datetime { get; set; }
		}

		private class CalendarDateTime
		{
			[JsonPropertyName("year")]
			public int Year { get; set; }

			[JsonPropertyName("month")]
			public int Month { get; set; }

			[JsonPropertyName("day")]
			public int Day { get; set; }
		}
	}
}
