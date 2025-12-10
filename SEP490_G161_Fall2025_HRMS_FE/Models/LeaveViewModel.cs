namespace SEP490_G161_Fall2025_HRMS_FE.Models.ViewModels
{
	public class LeaveViewModel
	{
		public int LeaveId { get; set; }
		public string EmployeeName { get; set; }
		public string Department { get; set; }

		
		public string Type { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public decimal? Days { get; set; }
		public string Reason { get; set; }
		public string Status { get; set; }

		public string? ApproverName { get; set; }

    }
    public class LeaveCreateViewModel
    {
        public Guid EmpId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int RemainingLeaveDays { get; set; }

        // form fields (bind on POST)
        public string Type { get; set; } = "Phép năm";
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    }
}
