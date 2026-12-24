using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class CreateEmployeeRequest
    {
        [Required(ErrorMessage = "Employee name is required.")]
        public string EmployeeName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        public string? Mobile { get; set; }

        [Range(0, 10000000, ErrorMessage = "Salary must be between 0 and 10000000.")]
        public decimal? Salary { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid department.")]
        public int DepartmentId { get; set; }

        public bool IsActive { get; set; }
    }
}