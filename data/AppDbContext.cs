using Microsoft.EntityFrameworkCore;
using ROAR.Models;

namespace ROAR.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<AccountStatus> AccountStatuses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ListingType> ListingTypes { get; set; }
        public DbSet<ItemCondition> ItemConditions { get; set; }
        public DbSet<ItemListing> ItemListings { get; set; }
        public DbSet<ItemImage> ItemImages { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<MeetupDetail> MeetupDetails { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Prevent multiple cascade paths on Transactions -> Users
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Claimer)
                .WithMany(u => u.ClaimedTransactions)
                .HasForeignKey(t => t.ClaimerID)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent multiple cascade paths on Notifications -> Users
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Initial Lookup Data
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { RoleID = 1, RoleName = "Student" },
                new UserRole { RoleID = 2, RoleName = "Admin" }
            );

            modelBuilder.Entity<AccountStatus>().HasData(
                new AccountStatus { AccountStatusID = 1, StatusName = "Active" },
                new AccountStatus { AccountStatusID = 2, StatusName = "Suspended" }
            );

            modelBuilder.Entity<ListingType>().HasData(
                new ListingType { ListingTypeID = 1, TypeName = "For Sale" },
                new ListingType { ListingTypeID = 2, TypeName = "Free/Donate" },
                new ListingType { ListingTypeID = 3, TypeName = "Exchange" },
                new ListingType { ListingTypeID = 4, TypeName = "For Recycling" }
            );

            modelBuilder.Entity<ItemCondition>().HasData(
                new ItemCondition { ItemConditionID = 1, ConditionName = "Brand New" },
                new ItemCondition { ItemConditionID = 2, ConditionName = "Like New" },
                new ItemCondition { ItemConditionID = 3, ConditionName = "Good" },
                new ItemCondition { ItemConditionID = 4, ConditionName = "Fair / For Parts" }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Textbooks & Reviewers" },
                new Category { CategoryID = 2, CategoryName = "School Supplies" },
                new Category { CategoryID = 3, CategoryName = "Uniforms & Apparel" },
                new Category { CategoryID = 4, CategoryName = "Electronics & Gadgets" },
                new Category { CategoryID = 5, CategoryName = "Recyclables" }
            );
        }
    }
}