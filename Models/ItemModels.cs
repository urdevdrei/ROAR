using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ROAR.Models
{
    [Table("categories")]
    public class Category
    {
        [Key]
        [Required]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        public ICollection<ItemListing>? ItemListings { get; set; }
    }

    [Table("listing_types")]
    public class ListingType
    {
        [Key]
        [Required]
        public int ListingTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string TypeName { get; set; } = string.Empty;

        public ICollection<ItemListing>? ItemListings { get; set; }
    }

    [Table("item_conditions")]
    public class ItemCondition
    {
        [Key]
        [Required]
        public int ItemConditionID { get; set; }

        [Required]
        [StringLength(50)]
        public string ConditionName { get; set; } = string.Empty;

        public ICollection<ItemListing>? ItemListings { get; set; }
    }

    [Table("item_listings")]
    public class ItemListing
    {
        [Key]
        [Required]
        public int ListingID { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserID { get; set; }

        [Required]
        [ForeignKey("Category")]
        public int CategoryID { get; set; }

        [Required]
        [ForeignKey("ListingType")]
        public int ListingTypeID { get; set; }

        [Required]
        [ForeignKey("ItemCondition")]
        public int ItemConditionID { get; set; }

        [Required]
        [StringLength(150)]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required]
        public DateTime ListingDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string ListingStatus { get; set; } = "Available";

        // Navigation Properties
        public User? User { get; set; }
        public Category? Category { get; set; }
        public ListingType? ListingType { get; set; }
        public ItemCondition? ItemCondition { get; set; }
        public ICollection<ItemImage>? ItemImages { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
        public string? Images { get; internal set; }
    }

    [Table("item_images")]
    public class ItemImage
    {
        [Key]
        [Required]
        public int ImageID { get; set; }

        [Required]
        [ForeignKey("ItemListing")]
        public int ListingID { get; set; }

        [Required]
        [Url]
        [StringLength(255)]
        public string ImageURL { get; set; } = string.Empty;

        [Required]
        public bool IsPrimary { get; set; }

        [Required]
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public ItemListing? ItemListing { get; set; }
    }
}