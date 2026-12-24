using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staybnb.Data;
using staybnb.Models;
using staybnb.Services;
namespace staybnb.Controllers;

[Authorize]
public class BookingsController : Controller {
    private readonly ActivityLogger _log;
    private readonly ApplicationDbContext _db;
    private readonly NotificationService _notifications;
    private readonly UserManager<ApplicationUser> _users;
    private readonly InvoiceService _invoiceService;

    public BookingsController(ApplicationDbContext db,
                                UserManager<ApplicationUser> users,
                                NotificationService notifications,
                                ActivityLogger log,
                                InvoiceService invoiceService) {
        _db = db;
        _users = users;
        _notifications = notifications;
        _log = log;
        _invoiceService = invoiceService;
    }

    [Authorize(Roles = "Guest"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int propertyId, DateTime checkIn, DateTime checkOut, int travelers = 1)
    {
        var property = await _db.HostProperties
            .FirstOrDefaultAsync(p => p.Id == propertyId && p.IsActive);

        if (property == null)
        {
            return NotFound();
        }

        if (checkIn.Date < DateTime.Today || checkOut.Date <= checkIn.Date ||
            travelers < 1 || travelers > property.MaxGuests)
        {
            return BadRequest("Invalid booking selections.");
        }

        var unavailable = await _db.Bookings.AnyAsync(b =>
            b.PropertyId == propertyId &&
            (b.Status == "Approved" || b.Status == "Cancellation Pending") &&
            checkIn.Date < b.CheckOutDate.Date &&
            checkOut.Date > b.CheckInDate.Date);

        if (unavailable)
        {
            return BadRequest("The property is not available for the selected dates.");
        }

        var nights = (checkOut.Date - checkIn.Date).Days;
        var nightlyAccommodation = travelers == 1 && property.SingleGuestPrice.HasValue
            ? property.SingleGuestPrice.Value
            : property.PricePerNight;

        var accommodationAmount = nightlyAccommodation * nights;
        var additionalGuestAmount = travelers > 2
            ? property.AdditionalGuestFee * (travelers - 2) * nights
            : 0m;
        var cleaningFeeAmount = property.CleaningFee;
        var serviceFeeAmount = property.ServiceFee;
        var total = accommodationAmount + additionalGuestAmount + cleaningFeeAmount + serviceFeeAmount;

        var guestId = _users.GetUserId(User)!;
        var booking = new Booking {
            PropertyId = property.Id,
            GuestId = guestId,
            CheckInDate = checkIn.Date,
            CheckOutDate = checkOut.Date,
            Travelers = travelers,
            AccommodationAmount = accommodationAmount,
            AdditionalGuestAmount = additionalGuestAmount,
            CleaningFeeAmount = cleaningFeeAmount,
            ServiceFeeAmount = serviceFeeAmount,
            TotalPrice = total,
            Status = "Pending"
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        await _notifications.CreateAsync(property.HostId, "Booking request", $"A new booking has been requested for {property.Title}.");
        await _log.LogAsync(guestId, "Booking created", $"Booking {booking.Id}; total R {total:N2}");
        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = "Guest")]
    public async Task<IActionResult> Mine()
    {
        var id = _users.GetUserId(User);
        var bookings = await _db.Bookings
            .Include(b => b.Property)
            .Where(b => b.GuestId == id)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(bookings);
    }

    [Authorize(Roles = "Host")]
    public async Task<IActionResult> HostRequests()
    {
        var id = _users.GetUserId(User);
        var bookings = await _db.Bookings
            .Include(b => b.Property)
            .Include(b => b.Guest)
            .Where(b => b.Property != null && b.Property.HostId == id)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(bookings);
    }

    [Authorize(Roles = "Host")]
    public async Task<IActionResult> DownloadInvoice(int id)
    {
        var hostId = _users.GetUserId(User);
        var booking = await _db.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Property)
                .ThenInclude(p => p!.Host)
            .FirstOrDefaultAsync(b => b.Id == id && b.Property != null &&
                                      b.Property.HostId == hostId && b.Status == "Approved");

        if (booking == null)
        {
            return NotFound();
        }

        if (booking.TotalPrice > 0 &&
            booking.AccommodationAmount + booking.AdditionalGuestAmount +
            booking.CleaningFeeAmount + booking.ServiceFeeAmount == 0) {
            return BadRequest("This booking does not contain the saved invoice pricing breakdown.");
        }

        var pdf = _invoiceService.GenerateInvoice(booking);
        return File(pdf, "application/pdf", $"Staybnb-Invoice-{booking.Id}.pdf");
    }

    [Authorize(Roles = "Host"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(int id, string decision)
    {
        var hostId = _users.GetUserId(User);
        var booking = await _db.Bookings
            .Include(b => b.Property)
            .FirstOrDefaultAsync(b => b.Id == id && b.Property != null &&
                                      b.Property.HostId == hostId && b.Status == "Pending");

        if (booking == null)
        {
            return NotFound();
        }

        if (decision == "Approve")
        {
            booking.Status = "Approved";
        }
        else if (decision == "Reject")
        {
            booking.Status = "Rejected";
        }
        else
        {
            return BadRequest("Invalid decision.");
        }
        await _db.SaveChangesAsync();
        await _notifications.CreateAsync(booking.GuestId, "Booking update", $"Your booking request is {booking.Status.ToLower()}.");
        await _log.LogAsync(hostId, "Booking status updated", $"Booking {id}: {booking.Status}");
        return RedirectToAction(nameof(HostRequests));
    }

    [Authorize(Roles = "Guest"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestCancellation(int id)
    {
        var guestId = _users.GetUserId(User);
        var booking = await _db.Bookings
            .Include(b => b.Property)
            .FirstOrDefaultAsync(b => b.Id == id && b.GuestId == guestId &&
                (b.Status == "Pending" || b.Status == "Approved"));

        if (booking == null)
        {
            return NotFound();
        }

        if (booking.Status == "Pending")
        {
            booking.Status = "Cancelled";
            await _db.SaveChangesAsync();
            if (booking.Property != null)
                await _notifications.CreateAsync(booking.Property.HostId, "Booking cancelled", $"Booking #{booking.Id} was cancelled by the guest.");
        }
        else
        {
            booking.Status = "Cancellation Pending";
            await _db.SaveChangesAsync();
            if (booking.Property != null)
            {
                await _notifications.CreateAsync(booking.Property.HostId, "Cancellation requested", $"The guest requested cancellation of booking #{booking.Id}.");
            }
        }

        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = "Host"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideCancellation(int id, string decision)
    {
        var hostId = _users.GetUserId(User);
        var booking = await _db.Bookings
            .Include(b => b.Property)
            .FirstOrDefaultAsync(b => b.Id == id && b.Property != null &&
                b.Property.HostId == hostId && b.Status == "Cancellation Pending");

        if (booking == null)
        {
            return NotFound();
        }

        if (decision == "Approve")
        {
            booking.Status = "Cancelled";
        }
        else if (decision == "Decline")
        {
            booking.Status = "Approved";
        }
        else
        {
            return BadRequest("Invalid decision.");
        }
        await _db.SaveChangesAsync();
        await _notifications.CreateAsync(booking.GuestId, "Cancellation update", decision == "Approve"
                                        ? $"Your cancellation request for booking #{booking.Id} was approved."
                                        : $"Your cancellation request for booking #{booking.Id} was declined.");
        await _log.LogAsync(hostId, "Cancellation decision", $"Booking {id}: {booking.Status}");
        return RedirectToAction(nameof(HostRequests));
    }

    [Authorize(Roles = "Guest"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(int bookingId, string documentUrl)
    {
        var guestId = _users.GetUserId(User);
        var booking = await _db.Bookings
            .Include(b => b.Property)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.GuestId == guestId && b.Status == "Approved");

        if (booking == null)
        {
            return NotFound();
        }

        if (!Uri.TryCreate(documentUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
        {
            return BadRequest("Invalid document URL.");
        }

        _db.GuestDocuments.Add(new GuestDocument
        {
            BookingId = bookingId,
            DocumentUrl = documentUrl,
            Status = "Pending"
        });
        await _db.SaveChangesAsync();

        if (booking.Property != null)
        {
            await _notifications.CreateAsync(booking.Property.HostId, "Guest document uploaded", $"A guest uploaded a document link for booking #{bookingId}.");
        }

        await _log.LogAsync(guestId, "Document uploaded", $"Booking {bookingId}");
        return RedirectToAction(nameof(Mine));
    }
}
