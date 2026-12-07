using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ROAR.Models
{
    [Table("claim_requests")]
    public class ClaimRequest
    {
        [Key]
        public int ClaimID { get; set; }

        [Required]
        public int ListingID { get; set; }

        [ForeignKey("ListingID")]
        public ItemListing? ItemListing { get; set; }

        [Required]
        public int ClaimerUserID { get; set; }

        [ForeignKey("ClaimerUserID")]
        public User? ClaimerUser { get; set; }

        [Required]
        [StringLength(150)]
        public string ClaimerEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Message { get; set; }

        [Required]
        [StringLength(30)]
        public string ClaimStatus { get; set; } = "Pending";

        public DateTime ClaimDate { get; set; } = DateTime.Now;
    }
}