using System;
using System.Collections.Generic;

namespace EmployeeManagement.DAL.Entities;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Mobile { get; set; }

    public decimal? Salary { get; set; }

    public int DepartmentId { get; set; }

    public bool IsActive { get; set; }

    public virtual Department Department { get; set; } = null!;
}
