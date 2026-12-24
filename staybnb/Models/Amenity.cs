using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//Listing ammenities for the property
public class Amenity {
    public int Id {get;set;}
    [Required, StringLength(50)]
    public string Name { get; set; } = "";
    [StringLength(50)]
    public string IconClass { get; set; } = "";
}