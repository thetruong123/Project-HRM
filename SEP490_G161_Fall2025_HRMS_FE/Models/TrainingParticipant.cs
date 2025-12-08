using SEP490_G161_Fall2025_HRMS_FE.Dtos;

namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public partial class TrainingParticipant
    {
        public int TrainingId { get; set; }

        public Guid EmpId { get; set; }

        public string? Status { get; set; }

        public decimal? Score { get; set; }

        public virtual EmployeeDetailsDto Emp { get; set; } = null!;

        public virtual Training Training { get; set; } = null!;
    }
}
