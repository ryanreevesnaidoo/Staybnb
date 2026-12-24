using System.ComponentModel.DataAnnotations;
namespace staybnb.Models;
//Messages on the different user accounts
public class Message{
    public int Id {get;set;}
    public string SenderId {get;set;} = "";
    public ApplicationUser? Sender {get;set;}
    public string RecipientId {get;set;} = "";
    public ApplicationUser? Recipient {get;set;}
    public bool IsRead {get;set;}
    [Required, StringLength(3000)] 
    public string Body {get;set;} = "";
    public DateTime SentAt {get;set;} = DateTime.UtcNow;
}