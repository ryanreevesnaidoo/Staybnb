using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
// Properties that are owned by the host
public class HostProperty {
    public int Id { get; set; }
    [Required, StringLength(110)]
    public string Title { get; set; } = "";
    [Required, StringLength(3000)]
    public string Description { get; set; } = "";
    [Range(1, 1000000)]
    public decimal PricePerNight { get; set; }
    [Range(1, 20)]
    public int MaxGuests { get; set; } = 2;
    [Range(0, 1000000)]
    public decimal? SingleGuestPrice { get; set; }
    [Range(0, 1000000)]
    public decimal AdditionalGuestFee { get; set; } = 0;
    [Required, StringLength(250)]
    public string Address { get; set; } = "";
    [Required, StringLength(110)]
    public string City { get; set; } = "";
    public string HostId { get; set; } = "";
    public ApplicationUser? Host { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal CleaningFee { get; set; } = 0;
    public decimal ServiceFee { get; set; } = 0;
    [Required, StringLength(60)]
    public string PropertyType { get; set; } = "Apartment";
    public string CheckInProcess { get; set; } = "Contact the host for check-in instructions.";
    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
    public ICollection<PropertyAmenity> Amenities { get; set; } = new List<PropertyAmenity>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}