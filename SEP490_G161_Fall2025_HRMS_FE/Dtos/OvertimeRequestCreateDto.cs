namespace SEP490_G161_Fall2025_HRMS_FE.Dtos
{
    public class OvertimeRequestCreateDto
    {
        public Guid EmpId { get; set; }
        public DateOnly OtDate { get; set; }
        public string Reason { get; set; } = "";
    }

}
