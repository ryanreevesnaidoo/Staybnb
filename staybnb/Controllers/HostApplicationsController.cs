using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Data;
using staybnb.Models;
using staybnb.Services;
using staybnb.ViewModels;
namespace staybnb.Controllers;

[Authorize(Roles = "Guest")]
public class HostApplicationsController : Controller {
    private readonly UserManager<ApplicationUser> _users;
    private readonly ActivityLogger _log;
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _environment;

    public HostApplicationsController(ApplicationDbContext db, UserManager<ApplicationUser> users, ActivityLogger log, IWebHostEnvironment environment) {
        _users = users;
        _log = log;
        _db = db;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Apply() => View(new HostApplicationViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(HostApplicationViewModel model)
    {
        var userId = _users.GetUserId(User)!;
        var pending = await _db.HostApplications.AnyAsync(a => a.ApplicantId == userId && a.Status == "Pending");
        if (pending)
        {
            ModelState.AddModelError("", "You already have a pending host application.");
            return View(model);
        }

        string imageUrl = model.ImageUrl?.Trim() ?? "";
        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var extension = Path.GetExtension(model.ImageFile.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(extension) || model.ImageFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Upload a JPG, JPEG, PNG or WEBP image no larger than 5 MB.");
                return View(model);
            }

            var folder = Path.Combine(_environment.WebRootPath, "uploads", "properties");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var path = Path.Combine(folder, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await model.ImageFile.CopyToAsync(stream);
            imageUrl = $"/uploads/properties/{fileName}";
        }
        else if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) ||
                 (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError(nameof(model.ImageUrl), "Upload an image or provide a valid HTTP/HTTPS image URL.");
            return View(model);
        }

        if (!ModelState.IsValid)
            return View(model);

        _db.HostApplications.Add(new HostApplication
        {
            ApplicantId = userId,
            Description = model.Description,
            PricePerNight = model.PricePerNight,
            Title = model.Title,
            City = model.City,
            Address = model.Address,
            PropertyType = model.PropertyType,
            ImageUrl = imageUrl,
            Status = "Pending"
        });

        await _db.SaveChangesAsync();
        await _log.LogAsync(userId, "Host application submitted", "Submitted a host application.");
        return RedirectToAction("Index", "Home");
    }
}
