using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//Images of the property listred
public class PropertyImage{
    public int Id {get;set;}
    public int PropertyId {get;set;}
    [Required]
    public string ImageUrl {get;set;} = "";
    public HostProperty? Property {get;set;}
}