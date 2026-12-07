using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ROAR.Models
{
    [Table("user_roles")]
    public class UserRole
    {
        [Key]
        [Required]
        [Range(1, int.MaxValue)]
        public int RoleID { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; } = string.Empty;

        public ICollection<User>? Users { get; set; }
    }

    [Table("account_statuses")]
    public class AccountStatus
    {
        [Key]
        [Required]
        [Range(1, int.MaxValue)]
        public int AccountStatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string StatusName { get; set; } = string.Empty;

        public ICollection<User>? Users { get; set; }
    }

    [Table("users")]
    public class User
    {
        [Key]
        [Required]
        public int UserID { get; set; }

        [Required]
        [ForeignKey("UserRole")]
        public int RoleID { get; set; }

        [Required]
        [ForeignKey("AccountStatus")]
        public int AccountStatusID { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string UstEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string StudentNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public UserRole? UserRole { get; set; }
        public AccountStatus? AccountStatus { get; set; }
        public ICollection<ItemListing>? ItemListings { get; set; }
        public ICollection<Transaction>? ClaimedTransactions { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}