using staybnb.Data;
using staybnb.Models;
namespace staybnb.Services;
//Handling notification creation
public class NotificationService{
    private readonly ApplicationDbContext _db;
    public NotificationService(ApplicationDbContext db) { _db = db; }
    //Creating the notification
    public async Task CreateAsync(string userId, string title, string body, string? link = null){
        _db.Notifications.Add(new Notification {
            UserId = userId,
            Title = title,
            Body = body,
            LinkUrl = link
        });
        await _db.SaveChangesAsync();//Updating database
    }
}