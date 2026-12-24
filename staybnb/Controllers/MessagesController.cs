using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using staybnb.Models;
using staybnb.Data;
using staybnb.Services;
namespace staybnb.Controllers;

[Authorize]
public class MessagesController : Controller {
    private readonly ActivityLogger _log;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public MessagesController(ActivityLogger log,
                                ApplicationDbContext db,
                                UserManager<ApplicationUser> users) {
        _log = log;
        _db = db;
        _users = users;
    }
    // Getting conversations and available recipients
    public async Task<IActionResult> Index(string? recipientId) {
        var id = _users.GetUserId(User);
        ViewBag.CurrentUserId = id;
        ViewBag.SelectedRecipientId = recipientId;
        ViewBag.Recipients = await _users.Users
            .Where(u => u.Id != id)
            .OrderBy(u => u.FirstName)
            .ToListAsync();

        var messages = await _db.Messages
            .Include(m => m.Recipient)
            .Include(m => m.Sender)
            .Where(m => m.RecipientId == id ||
                        m.SenderId == id)
            .OrderBy(m => m.SentAt)
            .ToListAsync();

        return View(messages);
    }

    // Marking a message as read
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id) {
        var userId = _users.GetUserId(User);
        var message = await _db.Messages
            .FirstOrDefaultAsync(m =>
                m.Id == id &&
                m.RecipientId == userId);

        if (message == null)
        {
            return NotFound();
        }
        message.IsRead = true;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index),
            new { recipientId = message.SenderId });
    }

    // Sending a message
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string body, string recipientId) {
        var senderId = _users.GetUserId(User);
        if (senderId == null)
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(body) || body.Length > 3000 || string.IsNullOrWhiteSpace(recipientId) || recipientId == senderId)
        {
            return BadRequest("Invalid message.");
        }

        var recipient = await _users
            .FindByIdAsync(recipientId);

        if (recipient == null)
        {
            return NotFound("Recipient not found.");
        }

        _db.Messages.Add(new Message
        {
            RecipientId = recipientId,
            SenderId = senderId,
            Body = body.Trim()
        });

        _db.Notifications.Add(new Notification
        {
            UserId = recipientId,
            Title = "New Message",
            Body = "You received a new message.",
            LinkUrl = "/Messages"
        });
        await _db.SaveChangesAsync();
        await _log.LogAsync(
            senderId,
            "Message sent",
            $"Recipient {recipientId}.");

        return RedirectToAction(nameof(Index),
            new { recipientId = recipientId });
    }
}