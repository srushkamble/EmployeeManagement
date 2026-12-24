using System;
using System.Collections.Generic;
using System.Text;


namespace EmployeeManagement.BLL.DTOs
{
    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string Email { get; set; }

        public string? Mobile { get; set; }

        public decimal? Salary { get; set; }

        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public bool IsActive { get; set; }
    }
}
