using System.ComponentModel.DataAnnotations;
namespace staybnb.ViewModels;

public class CreatePropertyViewModel {
    [Required, StringLength(110)] public string Title { get; set; } = "";
    [Required, StringLength(3000)] public string Description { get; set; } = "";
    [Range(1, 1000000)] public decimal PricePerNight { get; set; }
    [Range(1, 20)] public int MaxGuests { get; set; } = 2;
    [Range(0, 1000000)] public decimal? SingleGuestPrice { get; set; }
    [Range(0, 1000000)] public decimal AdditionalGuestFee { get; set; }
    [Required, StringLength(250)] public string Address { get; set; } = "";
    [Required, StringLength(110)] public string City { get; set; } = "";
    public decimal CleaningFee { get; set; }
    public decimal ServiceFee { get; set; }
    [Required, StringLength(60)] public string PropertyType { get; set; } = "Apartment";
    public string CheckInProcess { get; set; } = "Contact the host for check-in instructions.";
    public List<IFormFile> ImageFiles { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public List<string> SelectedAmenities { get; set; } = new();
    public List<int> RemoveImageIds { get; set; } = new();
    public List<PropertyImageViewModel> ExistingImages { get; set; } = new();
}
public class PropertyImageViewModel {
    public int Id { get; set; }
    public string ImageUrl { get; set; } = "";
}
