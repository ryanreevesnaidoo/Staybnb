using System.ComponentModel.DataAnnotations;
namespace staybnb.ViewModels;
//The users login page
public class LoginViewModel{
    //Login credentials
    [Required, EmailAddress] 
    public string Email {get;set;} = "";
    [Required, DataType(DataType.Password)] 
    public string Password {get;set;} = "";
    public bool RememberMe {get;set;}
}