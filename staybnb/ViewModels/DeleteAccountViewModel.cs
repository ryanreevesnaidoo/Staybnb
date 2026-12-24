using System.ComponentModel.DataAnnotations;
namespace staybnb.ViewModels;

public class DeleteAccountViewModel {
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [Compare(nameof(ConfirmationText), ErrorMessage = "Please enter the confirmation text correctly.")]
    [Display(Name = "Type DELETE to confirm")]
    public string Confirmation { get; set; } = "";
    public string ConfirmationText { get; set; } = "DELETE";
}
