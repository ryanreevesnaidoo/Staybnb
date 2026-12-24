using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Data;
using staybnb.Models;
namespace staybnb.Controllers;

[Authorize]
public class NotificationsController : Controller {
    private readonly UserManager<ApplicationUser> _users;
    private readonly ApplicationDbContext _db;

    public NotificationsController(ApplicationDbContext db, UserManager<ApplicationUser> users) {
        _users = users;
        _db = db;
    }

    public async Task<IActionResult> Index(int? selectedId) {
        var userId = _users.GetUserId(User);
        ViewBag.SelectedId = selectedId;
        return View(await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id) {
        var userId = _users.GetUserId(User);
        var notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        if (notification == null)
        {
            return NotFound();
        }
        notification.IsRead = true;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { selectedId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead() {
        var userId = _users.GetUserId(User);
        var unread = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();
        foreach (var notification in unread)
        {
            notification.IsRead = true;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}