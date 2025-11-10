using System.ComponentModel.DataAnnotations.Schema;

namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class AdvanceRequest
    {
        public int AdvanceRequestId { get; set; }
        public Guid SenderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = null!;
        public string? StatusMessage { get; set; }

        [ForeignKey(nameof(SenderId))]
        public virtual Employee? Sender { get; set; }
    }
}
