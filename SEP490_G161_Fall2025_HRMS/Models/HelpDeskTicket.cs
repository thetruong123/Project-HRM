using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class HelpDeskTicket
{
    public int TicketId { get; set; }

    public Guid? EmpId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? IthandlerId { get; set; }

    public string? PhotoUrl { get; set; }

    public int? Rating { get; set; }

    public int? Priority { get; set; }

    public string? Comment { get; set; } 

    public virtual Employee? Emp { get; set; }

    public virtual ICollection<HelpDeskLog> HelpDeskLogs { get; set; } = new List<HelpDeskLog>();

    public virtual Employee? Ithandler { get; set; }
}
