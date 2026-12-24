using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//Storing the guests documents
public class GuestDocument{
    public int Id {get;set;}
    public int BookingId {get;set;}
    public Booking? Booking {get;set;}
    [Required] public string DocumentUrl {get;set; } = "";
    public string Status {get;set;} = "Pending";
    public DateTime UploadedAt {get;set;} = DateTime.UtcNow;
}