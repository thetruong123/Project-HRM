namespace SEP490_G161_Fall2025_HRMS.Dtos
{
	public class HolidaysDto
	{
		public int HolidaysId { get; set; }
		public string Name { get; set; } = string.Empty;
		public DateOnly Date { get; set; }
		public string? Description { get; set; }
	}

	public class HolidaysCreateDto
	{
		public string Name { get; set; } = string.Empty;
		public DateOnly Date { get; set; }
		public string? Description { get; set; }
	}

	public class HolidaysUpdateDto
	{
		public string Name { get; set; } = string.Empty;
		public DateOnly Date { get; set; }
		public string? Description { get; set; }
	}
}
