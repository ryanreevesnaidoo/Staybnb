using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Data;
using staybnb.Models;
using staybnb.Services;
using staybnb.ViewModels;
namespace staybnb.Controllers;

public class AccountController : Controller {
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly ActivityLogger _log;
    private readonly NotificationService _notifications;
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _environment;

    public AccountController(UserManager<ApplicationUser> users, 
                            ActivityLogger log, 
                            SignInManager<ApplicationUser> signIn,
                            NotificationService notifications, 
                            ApplicationDbContext db, 
                            IWebHostEnvironment environment) {
        _users = users;
        _log = log;
        _signIn = signIn;
        _notifications = notifications;
        _db = db;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model) {
        if (!ModelState.IsValid) {
            return View(model);
        }
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName
        };
        var result = await _users.CreateAsync(user, model.Password);
        if (!result.Succeeded) {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model);
        }
        await _users.AddToRoleAsync(user, "Guest");
        await _log.LogAsync(user.Id, "Registration", "Registered as a guest");
        await _signIn.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null) {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signIn.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, false);

        if (result.Succeeded)
        {
            var user = await _users.FindByEmailAsync(model.Email);
            if (user == null || user.IsDeleted)
            {
                await _signIn.SignOutAsync();
                ModelState.AddModelError("", "This account is no longer available.");
                return View(model);
            }

            await _log.LogAsync(user.Id, "Login", "Login is successful!");
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError("", "Invalid email or password, please try again");
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var userId = _users.GetUserId(User);
        await _signIn.SignOutAsync();
        await _log.LogAsync(userId, "Logout", "Logout successful");
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyProfile()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null || user.IsDeleted) {
            return NotFound();
        }
        var roles = await _users.GetRolesAsync(user);
        var model = new ProfileViewModel {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? "",
            Role = string.Join(", ", roles),
            CreatedAt = user.CreatedAt
        };
        return View(model);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MyProfile(ProfileViewModel model)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null || user.IsDeleted) {
            return NotFound();
        }

        var roles = await _users.GetRolesAsync(user);
        model.Email = user.Email ?? "";
        model.Role = string.Join(", ", roles);
        model.CreatedAt = user.CreatedAt;
        ModelState.Remove(nameof(model.Email));
        ModelState.Remove(nameof(model.Role));
        ModelState.Remove(nameof(model.CreatedAt));

        if (!ModelState.IsValid) {
            return View(model);
        }
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        var result = await _users.UpdateAsync(user);
        if (result.Succeeded) {
            await _log.LogAsync(user.Id, "Profile Update", "User updated their profile");
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction(nameof(MyProfile));
        }
        foreach (var error in result.Errors) {
            ModelState.AddModelError("", error.Description);
        }
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View();

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) {
            return View(model);
        }
        var user = await _users.GetUserAsync(User);
        if (user == null || user.IsDeleted) {
            return NotFound();
        }
        var result = await _users.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded){
            await _signIn.RefreshSignInAsync(user);
            await _log.LogAsync(user.Id, "Password Change", "User changed their password");
            TempData["Success"] = "Password changed successfully.";
            return RedirectToAction(nameof(MyProfile));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null || user.IsDeleted)
            return NotFound();
        return View(new DeleteAccountViewModel());
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(DeleteAccountViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _users.GetUserAsync(User);
        if (user == null || user.IsDeleted)
            return NotFound();

        if (!await _users.CheckPasswordAsync(user, model.CurrentPassword))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "The current password is incorrect.");
            return View(model);
        }

        var roles = await _users.GetRolesAsync(user);
        var isHost = roles.Contains("Host");
        var isGuest = roles.Contains("Guest");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var properties = isHost
                ? await _db.HostProperties.Where(p => p.HostId == user.Id).ToListAsync()
                : new List<HostProperty>();
            var propertyIds = properties.Select(p => p.Id).ToList();

            var bookings = await _db.Bookings
                .Include(b => b.Property)
                .Where(b => (isGuest && b.GuestId == user.Id) ||
                            (isHost && propertyIds.Contains(b.PropertyId)))
                .ToListAsync();

            foreach (var booking in bookings)
            {
                if (booking.GuestId == user.Id && booking.Property != null && booking.Property.HostId != user.Id)
                {
                    await _notifications.CreateAsync(
                        booking.Property.HostId,
                        "Guest account deleted",
                        $"A guest associated with booking #{booking.Id} has deleted their Staybnb account. The booking and its associated records have been removed.");
                }

                if (isHost && propertyIds.Contains(booking.PropertyId) && booking.GuestId != user.Id)
                {
                    await _notifications.CreateAsync(
                        booking.GuestId,
                        "Host account deleted",
                        $"The host of your booking #{booking.Id} has deleted their Staybnb account. Your booking has been cancelled and the associated property has been removed.");
                }

                booking.Status = "Cancelled";
            }

            var bookingIds = bookings.Select(b => b.Id).ToList();
            var payments = await _db.Payments.Where(p => bookingIds.Contains(p.BookingId)).ToListAsync();
            _db.Payments.RemoveRange(payments);

            var documents = await _db.GuestDocuments.Where(d => bookingIds.Contains(d.BookingId)).ToListAsync();
            _db.GuestDocuments.RemoveRange(documents);
            _db.Bookings.RemoveRange(bookings);

            var wishlistItems = await _db.WishlistItems
                .Where(w => w.UserId == user.Id || propertyIds.Contains(w.PropertyId)).ToListAsync();
            _db.WishlistItems.RemoveRange(wishlistItems);

            var propertyReviews = await _db.Reviews.Where(r => propertyIds.Contains(r.PropertyId)).ToListAsync();
            _db.Reviews.RemoveRange(propertyReviews);

            var amenities = await _db.PropertyAmenities.Where(a => propertyIds.Contains(a.PropertyId)).ToListAsync();
            _db.PropertyAmenities.RemoveRange(amenities);

            var propertyImages = await _db.PropertyImages.Where(i => propertyIds.Contains(i.PropertyId)).ToListAsync();
            foreach (var image in propertyImages)
            {
                if (string.IsNullOrWhiteSpace(image.ImageUrl) ||
                    !image.ImageUrl.StartsWith("/uploads/properties/", StringComparison.OrdinalIgnoreCase))
                    continue;

                var fileName = Path.GetFileName(image.ImageUrl);
                var filePath = Path.Combine(_environment.WebRootPath, "uploads", "properties", fileName);
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }
            _db.PropertyImages.RemoveRange(propertyImages);
            _db.HostProperties.RemoveRange(properties);

            var hostApplications = await _db.HostApplications
                .Where(a => a.ApplicantId == user.Id).ToListAsync();
            _db.HostApplications.RemoveRange(hostApplications);

            var ownNotifications = await _db.Notifications.Where(n => n.UserId == user.Id).ToListAsync();
            _db.Notifications.RemoveRange(ownNotifications);

            var activityLogs = await _db.ActivityLogs.Where(a => a.UserId == user.Id).ToListAsync();
            foreach (var activity in activityLogs)
                activity.UserId = null;

            await _db.SaveChangesAsync();

            if (roles.Count > 0)
            {
                var removeRoles = await _users.RemoveFromRolesAsync(user, roles);
                if (!removeRoles.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", removeRoles.Errors.Select(e => e.Description)));
            }

            if (user.PasswordHash != null)
            {
                var removePassword = await _users.RemovePasswordAsync(user);
                if (!removePassword.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", removePassword.Errors.Select(e => e.Description)));
            }

            const string deletedSuffix = " (Deleted)";
            var lastName = user.LastName ?? "";
            user.LastName = lastName[..Math.Min(lastName.Length, 85 - deletedSuffix.Length)] + deletedSuffix;
            user.IsDeleted = true;
            user.Email = null;
            user.NormalizedEmail = null;
            user.PhoneNumber = null;
            user.PhoneNumberConfirmed = false;
            user.ProfilePictureUrl = null;
            user.UserName = $"deleted-{Guid.NewGuid():N}";
            user.NormalizedUserName = user.UserName.ToUpperInvariant();
            user.LockoutEnabled = true;
            user.LockoutEnd = DateTimeOffset.MaxValue;
            user.SecurityStamp = Guid.NewGuid().ToString();
            user.TwoFactorEnabled = false;
            user.AccessFailedCount = 0;

            var updateResult = await _users.UpdateAsync(user);
            if (!updateResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", updateResult.Errors.Select(e => e.Description)));

            await transaction.CommitAsync();
            await _signIn.SignOutAsync();
            TempData["Success"] = "Your account has been deleted and you have been signed out.";
            return RedirectToAction("Index", "Home");
        }
        catch
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "Something went wrong while deleting your account. No changes were saved. Please try again.");
            return View(model);
        }
    }
}
