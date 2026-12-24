using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.BLL.DTOs
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage = "User name is required.")]
        [StringLength(100, MinimumLength = 2)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; }
    }
}