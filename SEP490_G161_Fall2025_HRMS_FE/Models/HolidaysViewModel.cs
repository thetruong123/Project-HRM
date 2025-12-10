using System;
using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
	public class HolidaysViewModel
	{
		public int HolidaysId { get; set; }

		[Required(ErrorMessage = "Tên ngày lễ bắt buộc")]
		[Display(Name = "Tên ngày lễ")]
		public string Name { get; set; } = string.Empty;

		[Required(ErrorMessage = "Ngày bắt buộc")]
		[DataType(DataType.Date)]
		[Display(Name = "Ngày")]
		public DateOnly Date { get; set; }

		[Display(Name = "Mô tả")]
		public string? Description { get; set; }
	}
}
