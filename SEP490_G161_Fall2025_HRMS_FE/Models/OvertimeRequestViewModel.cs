using System.ComponentModel.DataAnnotations;

namespace SEP490_G161_Fall2025_HRMS_FE.Models
{
    public class OvertimeRequestViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime Otdate { get; set; }

        [Required]
        [StringLength(255)]
        public string Reason { get; set; }
    }

}
