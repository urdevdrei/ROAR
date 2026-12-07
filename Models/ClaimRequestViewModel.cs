using System.ComponentModel.DataAnnotations;

namespace ROAR.Models
{
    public class ClaimRequestViewModel
    {
        public int ListingID { get; set; }

        // Read-only summary fields
        public string ItemName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ConditionName { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public string ListingTypeName { get; set; } = string.Empty;
        public string StatusName { get; set; } = "Available";
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;

        // Form input fields
        [Required(ErrorMessage = "UST Email Address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@ust\.edu\.ph$", ErrorMessage = "Must be a valid @ust.edu.ph email address.")]
        public string ClaimerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact Number is required.")]
        [Phone(ErrorMessage = "Please enter a valid contact number.")]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Message { get; set; }
    }
}