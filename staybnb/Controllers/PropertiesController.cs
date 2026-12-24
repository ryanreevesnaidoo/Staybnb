using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Data;
using staybnb.Models;
using staybnb.Services;
using staybnb.ViewModels;
namespace staybnb.Controllers;

public class PropertiesController : Controller {
    private readonly ApplicationDbContext _db;
    private readonly ActivityLogger _log;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AvailableAmenities = {
        "Free Wi-Fi", 
        "Swimming pool", 
        "Free parking", 
        "Air conditioning",
        "Kitchen", 
        "TV",
        "Washing machine", 
        "Heating",
        "Workspace",
        "Balcony", 
        "BBQ facilities", 
        "Pet-friendly"
    };

    public PropertiesController(ApplicationDbContext db, ActivityLogger log, IWebHostEnvironment environment)
    {
        _db = db;
        _log = log;
        _environment = environment;
    }

    public async Task<IActionResult> Details(int id) {
        var property = await _db.HostProperties
            .Include(p => p.Images)
            .Include(p => p.Host)
            .Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (property == null)
        {
            return NotFound();
        }

        var unavailableBookings = await _db.Bookings
                                .Where(b => b.PropertyId == id && (b.Status == "Approved" || b.Status == "Cancellation Pending"))
                                .Select(b => new { b.CheckInDate, b.CheckOutDate })
                                .ToListAsync();

        var unavailableRanges = unavailableBookings.Select(b => new {
            start = b.CheckInDate.ToString("yyyy-MM-dd"),
            end = b.CheckOutDate.ToString("yyyy-MM-dd")
        });
        ViewBag.UnavailableRanges = JsonSerializer.Serialize(unavailableRanges);
        return View(property);
    }

    [Authorize(Roles = "Host")]
    public async Task<IActionResult> Mine()
    {
        var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var properties = await _db.HostProperties
                        .Include(p => p.Images)
                        .Where(p => p.HostId == hostId)
                        .OrderByDescending(p => p.CreatedAt)
                        .ToListAsync();
        return View(properties);
    }

    [Authorize(Roles = "Host")]
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.AvailableAmenities = AvailableAmenities;
        return View(new CreatePropertyViewModel());
    }

    [Authorize(Roles = "Host"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePropertyViewModel model)
    {
        ViewBag.AvailableAmenities = AvailableAmenities;
        ValidateImages(model.ImageFiles, model.ImageUrls);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var property = new HostProperty
        {
            Title = model.Title,
            Description = model.Description,
            PricePerNight = model.PricePerNight,
            MaxGuests = model.MaxGuests,
            SingleGuestPrice = model.SingleGuestPrice,
            AdditionalGuestFee = model.AdditionalGuestFee,
            Address = model.Address,
            City = model.City,
            HostId = hostId,
            CleaningFee = model.CleaningFee,
            ServiceFee = model.ServiceFee,
            PropertyType = model.PropertyType,
            CheckInProcess = model.CheckInProcess
        };

        _db.HostProperties.Add(property);
        await _db.SaveChangesAsync();
        await AddImagesAsync(property.Id, model.ImageFiles, model.ImageUrls);
        AddAmenities(property.Id, model.SelectedAmenities);
        await _db.SaveChangesAsync();
        await _log.LogAsync(hostId, "Property created", $"Created property {property.Id}: {property.Title}");
        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = "Host")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var property = await _db.HostProperties.Include(p => p.Images).Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id && p.HostId == hostId);
        if (property == null)
        {
            return NotFound();
        }

        ViewBag.AvailableAmenities = AvailableAmenities;
        return View(new CreatePropertyViewModel
        {
            Title = property.Title,
            Description = property.Description,
            PricePerNight = property.PricePerNight,
            MaxGuests = property.MaxGuests,
            SingleGuestPrice = property.SingleGuestPrice,
            AdditionalGuestFee = property.AdditionalGuestFee,
            Address = property.Address,
            City = property.City,
            CleaningFee = property.CleaningFee,
            ServiceFee = property.ServiceFee,
            PropertyType = property.PropertyType,
            CheckInProcess = property.CheckInProcess,
            SelectedAmenities = property.Amenities.Select(a => a.Name).ToList(),
            ExistingImages = property.Images.Select(i => new PropertyImageViewModel { Id = i.Id, ImageUrl = i.ImageUrl }).ToList()
        });
    }

    [Authorize(Roles = "Host"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreatePropertyViewModel model)
    {
        var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ViewBag.AvailableAmenities = AvailableAmenities;
        var property = await _db.HostProperties.Include(p => p.Images).Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id && p.HostId == hostId);
        if (property == null)
        {
            return NotFound();
        }

        ValidateImages(model.ImageFiles, model.ImageUrls);
        if (!ModelState.IsValid)
        {
            model.ExistingImages = property.Images.Select(i => new PropertyImageViewModel { Id = i.Id, ImageUrl = i.ImageUrl }).ToList();
            return View(model);
        }

        property.Title = model.Title;
        property.Description = model.Description;
        property.PricePerNight = model.PricePerNight;
        property.MaxGuests = model.MaxGuests;
        property.SingleGuestPrice = model.SingleGuestPrice;
        property.AdditionalGuestFee = model.AdditionalGuestFee;
        property.Address = model.Address;
        property.City = model.City;
        property.CleaningFee = model.CleaningFee;
        property.ServiceFee = model.ServiceFee;
        property.PropertyType = model.PropertyType;
        property.CheckInProcess = model.CheckInProcess;

        var imagesToRemove = property.Images.Where(i => model.RemoveImageIds.Contains(i.Id)).ToList();
        foreach (var image in imagesToRemove)
            DeleteLocalImage(image.ImageUrl);
        _db.PropertyImages.RemoveRange(imagesToRemove);

        _db.PropertyAmenities.RemoveRange(property.Amenities);
        AddAmenities(property.Id, model.SelectedAmenities);
        await AddImagesAsync(property.Id, model.ImageFiles, model.ImageUrls);
        await _db.SaveChangesAsync();
        await _log.LogAsync(hostId, "Property updated", $"Updated property {property.Id}: {property.Title}");
        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = "Host"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var property = await _db.HostProperties.Include(p => p.Images).Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id && p.HostId == hostId);
        if (property == null)
        {
            return NotFound();
        }

        if (await _db.Bookings.AnyAsync(b => b.PropertyId == id))
        {
            TempData["Message"] = "This property cannot be deleted while booking records exist.";
            return RedirectToAction(nameof(Mine));
        }

        var wishlist = await _db.WishlistItems.Where(w => w.PropertyId == id).ToListAsync();
        var reviews = await _db.Reviews.Where(r => r.PropertyId == id).ToListAsync();
        _db.WishlistItems.RemoveRange(wishlist);
        _db.Reviews.RemoveRange(reviews);
        _db.PropertyAmenities.RemoveRange(property.Amenities);
        foreach (var image in property.Images)
            DeleteLocalImage(image.ImageUrl);
        _db.PropertyImages.RemoveRange(property.Images);
        _db.HostProperties.Remove(property);
        await _db.SaveChangesAsync();
        await _log.LogAsync(hostId, "Property deleted", $"Deleted property {id}");
        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = "Host"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var property = await _db.HostProperties.FirstOrDefaultAsync(p => p.Id == id && p.HostId == hostId);
        if (property == null)
        {
            return NotFound();
        }
        property.IsActive = !property.IsActive;
        await _db.SaveChangesAsync();
        await _log.LogAsync(hostId, "Property status updated", $"Property {id}: {property.IsActive}");
        return RedirectToAction(nameof(Mine));
    }

    private void ValidateImages(List<IFormFile> files, List<string> urls)
    {
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        foreach (var file in files.Where(f => f.Length > 0))
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(extension) || file.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(CreatePropertyViewModel.ImageFiles), "Images must be JPG, JPEG, PNG or WEBP and no larger than 5 MB.");
            }
        }

        foreach (var rawUrl in urls.Where(u => !string.IsNullOrWhiteSpace(u)))
        {
            if (!Uri.TryCreate(rawUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                ModelState.AddModelError(nameof(CreatePropertyViewModel.ImageUrls), "Please provide valid HTTP or HTTPS image URLs.");
            }
        }
    }

    private async Task AddImagesAsync(int propertyId, List<IFormFile> files, List<string> urls)
    {
        var folder = Path.Combine(_environment.WebRootPath, "uploads", "properties");
        Directory.CreateDirectory(folder);
        foreach (var file in files.Where(f => f.Length > 0)) {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var path = Path.Combine(folder, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            _db.PropertyImages.Add(new PropertyImage { PropertyId = propertyId, ImageUrl = $"/uploads/properties/{fileName}" });
        }
        foreach (var url in urls.Where(u => !string.IsNullOrWhiteSpace(u)))
        {
            _db.PropertyImages.Add(new PropertyImage { PropertyId = propertyId, ImageUrl = url.Trim() });
        }
    }

    private void AddAmenities(int propertyId, IEnumerable<string> selected) {
        foreach (var name in selected.Where(AvailableAmenities.Contains).Distinct())
        {
            _db.PropertyAmenities.Add(new PropertyAmenity { PropertyId = propertyId, Name = name });
        }
    }

    private void DeleteLocalImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/uploads/properties/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        var fileName = Path.GetFileName(imageUrl);
        var path = Path.Combine(_environment.WebRootPath, "uploads", "properties", fileName);
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
    }
}