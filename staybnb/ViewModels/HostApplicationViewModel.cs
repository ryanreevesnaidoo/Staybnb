using System.ComponentModel.DataAnnotations;
namespace staybnb.ViewModels;

public class HostApplicationViewModel {
    [Required, StringLength(100)] public string Title { get; set; } = "";
    [Required, StringLength(3000)] public string Description { get; set; } = "";
    [Required, StringLength(250)] public string Address { get; set; } = "";
    [Required, StringLength(100)] public string City { get; set; } = "";
    [Range(1, 1000000)] public decimal PricePerNight { get; set; }
    public string ImageUrl { get; set; } = "";
    public IFormFile? ImageFile { get; set; }
    [Required] public string PropertyType { get; set; } = "Apartment";
}
