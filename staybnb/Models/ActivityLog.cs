using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//The activity log is to track different actions made on the platform and is only accessible by the super admin user
public class ActivityLog {
    public int Id { get; set; }
    public string? IpAddress { get; set; } //Optional IP address
    public string Details { get; set; } = "";
    public string? UserId { get; set; }
    [Required, StringLength(110)]
    public string Action { get; set; } = "";
    [StringLength(2000)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}