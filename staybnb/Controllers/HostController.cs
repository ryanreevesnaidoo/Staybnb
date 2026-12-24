using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using staybnb.Data;
using staybnb.Models;
using Microsoft.EntityFrameworkCore;
namespace staybnb.Controllers;

[Authorize(Roles = "Host")]
public class HostController : Controller {
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    public HostController(ApplicationDbContext db, UserManager<ApplicationUser> users){
        _db = db;
        _users = users;
    }
    public async Task<IActionResult> Index(){
        var id = _users.GetUserId(User);
        ViewBag.Properties = await _db.HostProperties.CountAsync(p => p.HostId == id);
        ViewBag.PendingBookings = await _db.Bookings.CountAsync(b => b.Property!.HostId == id && b.Status == "Pending");
        ViewBag.Bookings = await _db.Bookings.CountAsync(b => b.Property!.HostId == id);
        return View();
    }
    //Displaying documents for the bookings
    public async Task<IActionResult> Documents(){
        var id = _users.GetUserId(User);
        return View(await _db.GuestDocuments
            .Include(d => d.Booking)
            .ThenInclude(b => b!.Property)
            .Include(d => d.Booking)
            .ThenInclude(b => b!.Guest)
            .Where(d => d.Booking!.Property!.HostId == id)
            .ToListAsync()
        );
    }
    //Verification of documents
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyDocument(string decision, int id){
        var hostId = _users.GetUserId(User);
        var document = await _db.GuestDocuments
            .Include(d => d.Booking)
            .ThenInclude(b => b!.Property)
            .FirstOrDefaultAsync(d => d.Id == id && d.Booking!.Property!
            .HostId == hostId
        );
        document.Status = decision;
        document.Booking!.GuestDocumentVerified = decision == "Verified";
        if (decision == "Verified"){
            document.Booking.Status = "CheckedIn";
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Documents));
    }
    //Updating the check ins
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCheckIn(int propertyId, string checkInProcess){
        var id = _users.GetUserId(User);
        var property = await _db.HostProperties
            .FirstOrDefaultAsync(p => p.Id == propertyId && p.HostId == id
        );
        property.CheckInProcess = checkInProcess;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}