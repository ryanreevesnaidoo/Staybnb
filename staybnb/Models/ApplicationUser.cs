using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;

public class ApplicationUser : IdentityUser {
    [Required, StringLength(85)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(85)]
    public string LastName { get; set; } = "";

    public string? ProfilePictureUrl { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
}
