using System.ComponentModel.DataAnnotations;

namespace Nananom_Farm.Models
{
    public class LoginUserDto
    {
        [Required(ErrorMessage = "Email is required"), EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$",
        ErrorMessage = "Password must be at least 8 chars long, contain uppercase, lowercase and a digit.")]
        public string? Password { get; set; }
    }
}
