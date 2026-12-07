using System.ComponentModel.DataAnnotations;

namespace ROAR.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "UST Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@ust\.edu\.ph$", ErrorMessage = "Must be a valid @ust.edu.ph email.")]
        public string UstEmail { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}