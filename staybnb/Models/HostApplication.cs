using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//Application for guest to become a host
public class HostApplication{
    public int Id{get;set;}
    public string ApplicantId{get;set;} = "";
    public ApplicationUser? Applicant{get;set;}
    [Required, StringLength(100)] public string Title {get;set;} = "";
    [Required, StringLength(100)] public string City {get;set;} = "";
    [Required, StringLength(3000)] public string Description {get;set;} = "";
    [Required, StringLength(250)] public string Address {get;set;} = "";
    [Required] public string ImageUrl {get;set;} = "";
    [Range(1, 1000000)] public decimal PricePerNight {get;set;}
    [Required, StringLength(60)] public string PropertyType {get;set;} = "Apartment";
    public string Status {get;set;} = "Pending";
    public string? ReviewedById {get;set;}
    public DateTime? ReviewedAt {get;set;}
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}