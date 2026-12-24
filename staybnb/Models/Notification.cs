using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
// Represents an in-app notification.
public class Notification{
    public int Id {get;set;}
    public string UserId {get;set;} = "";
    public ApplicationUser? User {get;set;}
    public string? LinkUrl {get;set;}
    public bool IsRead {get;set;}
    [Required, StringLength(155)] 
    public string Title {get;set;} = "";
    [Required, StringLength(2000)] 
    public string Body {get;set;} = "";
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
}