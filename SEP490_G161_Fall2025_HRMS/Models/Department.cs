using System;
using System.Collections.Generic;

namespace SEP490_G161_Fall2025_HRMS.Models;

public partial class Department
{
    public int DeptId { get; set; }

    public string Name { get; set; } = null!;
    public string Abbreviation { get; set; } = null!;

    public int? ParentId { get; set; }

    public Guid? HeadEmpId { get; set; }
    public string Status { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Employee? HeadEmp { get; set; }

    public virtual ICollection<Department> InverseParent { get; set; } = new List<Department>();

    public virtual Department? Parent { get; set; }
    public virtual ICollection<Notifications> Notifications { get; set; } = new List<Notifications>();
    public virtual ICollection<EmployeeSummaryWorkUnit> EmployeeSummaryWorkUnits { get; set; }
    public virtual ICollection<DepartmentSummaryWorkUnit> DepartmentSummaryWorkUnits { get; set; }
}
