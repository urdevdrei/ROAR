using System.ComponentModel.DataAnnotations;

namespace ROAR.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "UST Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@ust\.edu\.ph$", ErrorMessage = "Must be a valid @ust.edu.ph email.")]
        public string UstEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Student Number must be 10 digits (e.g., 2024123456).")]
        public string StudentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}