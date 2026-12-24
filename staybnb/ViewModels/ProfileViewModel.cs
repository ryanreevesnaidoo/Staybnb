using System.ComponentModel.DataAnnotations;
namespace staybnb.ViewModels;

public class ProfileViewModel {
    [Required]
    [StringLength(85)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [Required]
    [StringLength(85)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}