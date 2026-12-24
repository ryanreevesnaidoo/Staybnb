using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Data;
namespace staybnb.Controllers;

//Landing page
public class HomeController : Controller {
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db){ 
        _db = db;
    }
    public async Task<IActionResult> Index(string? type, string? city){
        var query = _db.HostProperties.Include(p => p.Images).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(city)) {
            query = query.Where(p => p.City.Contains(city));
        }
        if (!string.IsNullOrWhiteSpace(type)){
            query = query.Where(p => p.PropertyType == type);
        }
        ViewBag.City = city; ViewBag.Type = type;
        return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync()); 
    }
    public IActionResult Error() => View();
}