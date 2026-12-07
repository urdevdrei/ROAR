namespace ROAR.Models
{
    public class AccountSummaryViewModel
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UstEmail { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public string AccountStatus { get; set; } = "Verified Student";

        public List<ItemListing> MyPostedListings { get; set; } = new();
        public List<UserClaimSummaryItem> MyClaimRequests { get; set; } = new();
    }

    public class UserClaimSummaryItem
    {
        public int ListingID { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public string ClaimStatus { get; set; } = "Pending";
    }
}