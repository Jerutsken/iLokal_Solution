using Microsoft.EntityFrameworkCore;
using iLokal.Models;

namespace iLokal.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Each DbSet becomes a table in the database

    // Core marketplace
    public DbSet<Region> Regions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Seller> Sellers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }

    // Shopping and orders
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Review> Reviews { get; set; }

    // Hidden Local
    public DbSet<DiscoveryLabel> DiscoveryLabels { get; set; }
    public DbSet<ProductDiscoveryLabel> ProductDiscoveryLabels { get; set; }
    public DbSet<ProductView> ProductViews { get; set; }

    // Local Product Passport
    public DbSet<Passport> Passports { get; set; }
    public DbSet<PassportStamp> PassportStamps { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<PassportBadge> PassportBadges { get; set; }
    public DbSet<Challenge> Challenges { get; set; }
    public DbSet<UserChallenge> UserChallenges { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Keys ----
        // Join table with a composite primary key
        modelBuilder.Entity<ProductDiscoveryLabel>().HasKey(x => new { x.ProductID, x.LabelID });

        // Alternate key so PassportStamp can point at a product AND its region together
        modelBuilder.Entity<Product>().HasAlternateKey(p => new { p.ProductID, p.RegionID });

        // ---- Relationships that need explicit mappings ----
        // Region and Seller both point to Product, so each side is mapped explicitly
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Seller).WithMany(s => s.Products)
            .HasForeignKey(p => p.SellerID);
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Region).WithMany(r => r.Products)
            .HasForeignKey(p => p.RegionID);

        // Composite foreign key: a stamp's (ProductID, RegionID) must match a product's alternate key
        modelBuilder.Entity<PassportStamp>()
            .HasOne(s => s.Product).WithMany()
            .HasForeignKey(s => new { s.ProductID, s.RegionID })
            .HasPrincipalKey(p => new { p.ProductID, p.RegionID });
        modelBuilder.Entity<PassportStamp>()
            .HasOne(s => s.Region).WithMany()
            .HasForeignKey(s => s.RegionID);

        // One passport per user
        modelBuilder.Entity<Passport>()
            .HasOne(p => p.User).WithOne(u => u.Passport)
            .HasForeignKey<Passport>(p => p.UserID);

        // One review per order item (zero or one)
        modelBuilder.Entity<Review>()
            .HasOne(r => r.OrderItem).WithOne(i => i.Review)
            .HasForeignKey<Review>(r => r.OrderItemID);

        // ---- Unique indexes ----
        modelBuilder.Entity<Region>().HasIndex(r => r.RegionName).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
        modelBuilder.Entity<DiscoveryLabel>().HasIndex(l => l.LabelName).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<OrderItem>().HasIndex(i => new { i.OrderID, i.ProductID }).IsUnique();

        // A product appears once per cart
        modelBuilder.Entity<CartItem>().HasIndex(i => new { i.CartID, i.ProductID }).IsUnique();

        // Passport: one per user, and one stamp per region per passport
        modelBuilder.Entity<Passport>().HasIndex(p => p.UserID).IsUnique();
        modelBuilder.Entity<PassportStamp>().HasIndex(s => new { s.PassportID, s.RegionID }).IsUnique();

        // A badge is earned once per passport, and a challenge is joined once per user
        modelBuilder.Entity<PassportBadge>().HasIndex(b => new { b.PassportID, b.BadgeID }).IsUnique();
        modelBuilder.Entity<UserChallenge>().HasIndex(c => new { c.UserID, c.ChallengeID }).IsUnique();

        // One review per order item
        modelBuilder.Entity<Review>().HasIndex(r => r.OrderItemID).IsUnique();

        // Only one Active cart per user (CheckedOut carts can pile up)
        modelBuilder.Entity<Cart>()
            .HasIndex(c => c.UserID)
            .IsUnique()
            .HasFilter("\"Status\" = 'Active'");

        // ---- Delete rules ----
        // Kept at the END so it also covers the relationships configured above.
        // Deleting a parent that still has children is blocked instead of cascading.
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
