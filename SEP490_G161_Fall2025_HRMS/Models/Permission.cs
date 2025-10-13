using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Permission
{
    public int PermissionId { get; set; }
    public int ResourceId { get; set; }
    public string Action { get; set; } = null!; // Create, Read, Update, Delete

    public virtual Resource Resource { get; set; } = null!;
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
