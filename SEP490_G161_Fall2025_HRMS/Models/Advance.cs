using System.ComponentModel.DataAnnotations.Schema;

namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class Advance
    {
        public int AdvanceId { get; set; }
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ApprovalDate { get; set; }

        [ForeignKey(nameof(SenderId))]
        public virtual Employee? Sender { get; set; }
        [ForeignKey(nameof(ReceiverId))]
        public virtual Employee? Receiver { get; set; }

    }
}
