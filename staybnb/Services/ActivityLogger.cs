using staybnb.Data;
using staybnb.Models;
namespace staybnb.Services; 
//Logging all events to the databse for refernece 
public class ActivityLogger{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _http;
    public ActivityLogger(ApplicationDbContext db, IHttpContextAccessor http){
        _http = http;
        _db = db;
    }
    //Adding the activity record 
    public async Task LogAsync(string? userId, string action, string details = ""){
        _db.ActivityLogs.Add(new ActivityLog{
            UserId = userId,
            Details = details,
            Action = action,
            IpAddress = _http.HttpContext?.Connection.RemoteIpAddress?.ToString() 
        }
        );
        await _db.SaveChangesAsync();
    }
}