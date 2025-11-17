namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class Holidays
    {
        public int HolidaysId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public string? Description { get; set; }

    }
}
