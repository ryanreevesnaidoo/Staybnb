using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
// Booking details
public class Booking {
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string GuestId { get; set; } = "";
    public ApplicationUser? Guest { get; set; }

    [Range(1, 20)]
    public int Travelers { get; set; } = 1;
    public decimal AccommodationAmount { get; set; } = 0;
    public decimal AdditionalGuestAmount { get; set; } = 0;
    public decimal CleaningFeeAmount { get; set; } = 0;
    public decimal ServiceFeeAmount { get; set; } = 0;
    public decimal TotalPrice { get; set; }
    public HostProperty? Property { get; set; }
    public bool GuestDocumentVerified { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
