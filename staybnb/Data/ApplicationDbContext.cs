using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using staybnb.Models;

namespace staybnb.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<HostProperty> HostProperties => Set<HostProperty>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<HostApplication> HostApplications => Set<HostApplication>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<GuestDocument> GuestDocuments => Set<GuestDocument>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<PropertyAmenity> PropertyAmenities => Set<PropertyAmenity>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<HostProperty>().Property(x => x.PricePerNight).HasPrecision(18, 2);
        builder.Entity<HostProperty>().Property(x => x.SingleGuestPrice).HasPrecision(18, 2);
        builder.Entity<HostProperty>().Property(x => x.AdditionalGuestFee).HasPrecision(18, 2);
        builder.Entity<HostProperty>().Property(x => x.CleaningFee).HasPrecision(18, 2);
        builder.Entity<HostProperty>().Property(x => x.ServiceFee).HasPrecision(18, 2);
        builder.Entity<HostApplication>().Property(x => x.PricePerNight).HasPrecision(18, 2);

        builder.Entity<HostProperty>()
            .HasOne(x => x.Host).WithMany().HasForeignKey(x => x.HostId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Message>()
            .HasOne(x => x.Recipient).WithMany().HasForeignKey(x => x.RecipientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Booking>().Property(x => x.TotalPrice).HasPrecision(18, 2);
        builder.Entity<Booking>().Property(x => x.AccommodationAmount).HasPrecision(18, 2);
        builder.Entity<Booking>().Property(x => x.AdditionalGuestAmount).HasPrecision(18, 2);
        builder.Entity<Booking>().Property(x => x.CleaningFeeAmount).HasPrecision(18, 2);
        builder.Entity<Booking>().Property(x => x.ServiceFeeAmount).HasPrecision(18, 2);
        builder.Entity<Booking>()
            .HasOne(x => x.Guest).WithMany().HasForeignKey(x => x.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);

        builder.Entity<WishlistItem>()
            .HasIndex(x => new { x.UserId, x.PropertyId }).IsUnique();

        builder.Entity<Notification>()
            .HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
