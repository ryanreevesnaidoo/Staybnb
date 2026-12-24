using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//Guest leaving a review on the property
public class Review{
    public int Id {get;set;}
    public int PropertyId {get;set;}
    public HostProperty? Property {get;set;}
    public string ReviewerId {get;set;} = "";
    [StringLength(1000)] 
    public string Comment {get;set;} = "";
    public ApplicationUser? Reviewer {get;set;}
    [Range(1, 5)] public int Rating {get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
}