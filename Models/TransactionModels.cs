using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ROAR.Models
{
    [Table("transactions")]
    public class Transaction
    {
        [Key]
        [Required]
        public int TransactionID { get; set; }

        [Required]
        [ForeignKey("ItemListing")]
        public int ListingID { get; set; }

        [Required]
        [ForeignKey("Claimer")]
        public int ClaimerID { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        // Navigation Properties
        public ItemListing? ItemListing { get; set; }
        public User? Claimer { get; set; }
        public MeetupDetail? MeetupDetail { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }

    [Table("meetup_details")]
    public class MeetupDetail
    {
        [Key]
        [Required]
        public int MeetupID { get; set; }

        [Required]
        [ForeignKey("Transaction")]
        public int TransactionID { get; set; }

        [Required]
        [StringLength(100)]
        public string CampusLocation { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDateTime { get; set; }

        [Required]
        [StringLength(30)]
        public string MeetupStatus { get; set; } = "Scheduled";

        public Transaction? Transaction { get; set; }
    }

    [Table("notifications")]
    public class Notification
    {
        [Key]
        [Required]
        public int NotificationID { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserID { get; set; }

        [Required]
        [ForeignKey("Transaction")]
        public int TransactionID { get; set; }

        [Required]
        [StringLength(255)]
        public string NotificationMessage { get; set; } = string.Empty;

        [Required]
        public bool IsRead { get; set; } = false;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User? User { get; set; }
        public Transaction? Transaction { get; set; }
    }
}