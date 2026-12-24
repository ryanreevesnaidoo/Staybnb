using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Models;
using staybnb.Services;
using staybnb.Data;
namespace staybnb.Controllers;

//Super admin - what they can do, access restricted solely to super admin
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminController : Controller {
    private readonly UserManager<ApplicationUser> _users;
    private readonly ApplicationDbContext _db;
    private readonly ActivityLogger _log;
    private readonly NotificationService _notifications;
    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users, NotificationService notifications, ActivityLogger log) { 
        _db = db;
        _users = users;
        _notifications = notifications;
        _log = log;
    }
    //Admin dashboard
    public async Task<IActionResult> Index() {
        ViewBag.Users = await _db.Users.CountAsync();
        ViewBag.Bookings = await _db.Bookings.CountAsync();
        ViewBag.PendingApplications = await _db.HostApplications.CountAsync(a=>a.Status=="Pending");
        return View();
    }
    //Host applications
    public async Task<IActionResult> Applications() => View(await _db.HostApplications.Include(a => a.Applicant).OrderBy(a => a.SubmittedAt).ToListAsync());
    //Application statusm (approval or denial)
    [HttpPost, ValidateAntiForgeryToken] 
    public async Task<IActionResult> ReviewApplication(int id, string decision) {
        var application = await _db.HostApplications.FirstOrDefaultAsync(a => a.Id == id && a.Status == "Pending");
        if (application == null)
        {
            return NotFound();
        }
        //Approved
        if (decision == "Approve"){
            var user = await _users.FindByIdAsync(application.ApplicantId);
            if (user == null)
            {
                return NotFound();
            }
            var oldGuestRole = await _users.IsInRoleAsync(user, "Guest");
            if (oldGuestRole) await _users.RemoveFromRoleAsync(user, "Guest");
            if (!await _users.IsInRoleAsync(user, "Host"))
            {
                await _users.AddToRoleAsync(user, "Host");
            }
            var property = new HostProperty { Title = application.Title, 
                                            Description = application.Description, 
                                            PricePerNight = application.PricePerNight, 
                                            Address = application.Address, 
                                            City = application.City, 
                                            PropertyType = application.PropertyType, 
                                            HostId = user.Id, 
                                            IsActive = true 
            };
            _db.HostProperties.Add(property);
            await _db.SaveChangesAsync();
            _db.PropertyImages.Add(new PropertyImage {
                PropertyId = property.Id,
                ImageUrl = application.ImageUrl 
            }
            );
            application.Status = "Approved";
            await _notifications.CreateAsync(user.Id, "Host Application Approved", $"Your property application for {property.Title} has been approved.", "/Properties/Mine");
        }
        //Rejected
        else if (decision == "Reject"){
            application.Status = "Rejected";
            await _notifications.CreateAsync(application.ApplicantId, "Host Application Rejected", "Your host application was not approved.");
        }
        application.ReviewedById = _users.GetUserId(User);
        application.ReviewedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _log.LogAsync(_users.GetUserId(User), "Host application reviewed", $"Application {id}: {decision}");
        return RedirectToAction(nameof(Applications)); 
    }
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Users() => View(await _users.Users.OrderBy(u => u.Email).ToListAsync());
    [Authorize(Roles = "SuperAdmin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Promote(string userId) {
        var user = await _users.FindByIdAsync(userId);
        if (await _users.IsInRoleAsync(user, "SuperAdmin")) {
            return BadRequest("Cannot be changed");
        }
        if (await _users.IsInRoleAsync(user, "Host")) {
            return BadRequest("Cannot be changed");
        }
        if (await _users.IsInRoleAsync(user, "Guest")) {
            await _users.RemoveFromRoleAsync(user, "Guest");
        }
        await _log.LogAsync(_users.GetUserId(User), "Role changed successfully");
        return RedirectToAction(nameof(Users));
    }
    public async Task<IActionResult> Audit() => View(await _db.ActivityLogs.OrderByDescending(a => a.CreatedAt).Take(500).ToListAsync());
}