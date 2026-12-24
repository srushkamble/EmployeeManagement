using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.BLL.DTOs
{
    public class CreateDepartmentRequest
    {
        [Required(ErrorMessage = "Department name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Department name must be between 2 and 100 characters.")]
        public string DepartmentName { get; set; }

        public bool IsActive { get; set; } = true;
    }
}