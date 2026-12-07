using GBC_Travel.Data;
using GBC_Travel.Models;
using GBC_Travel.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

// Every action needs a signed-in user. Signed-out visitors are redirected to the Login page.
[Authorize(Roles = "Traveller")]
public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(ApplicationDbContext context, UserManager<IdentityUser> userManager,
        ILogger<BookingsController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Bookings/Create?hotelId=3   (or ?flightId=2 / ?carRentalId=5)
    [HttpGet]
    public async Task<IActionResult> Create(int? flightId, int? hotelId, int? carRentalId)
    {
        var vm = new BookingCreateViewModel { FlightId = flightId, HotelId = hotelId, CarRentalId = carRentalId };

        var listing = await LoadListingAsync(vm);
        if (listing == null) return NotFound();

        if (vm.Available < 1)
        {
            TempData["Error"] = $"Sorry, \u201C{vm.Title}\u201D is fully booked.";
            return RedirectToListing(vm);
        }

        if (vm.NeedsDates)
        {
            vm.StartDate = DateTime.Today.AddDays(1);
            vm.Duration = 1;
        }
        return View(vm);
    }

    // POST: /Bookings/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel vm)
    {
        // Never trust the posted summary: load the listing from the database again.
        var listing = await LoadListingAsync(vm);
        if (listing == null) return NotFound();

        // Availability check: the request cannot exceed what is left
        if (vm.Quantity > vm.Available)
        {
            ModelState.AddModelError(nameof(vm.Quantity),
                vm.Available == 0
                    ? $"Sorry, there are no {vm.QuantityNoun} left."
                    : $"Only {vm.Available} {vm.QuantityNoun} available. Please request {vm.Available} or fewer.");
        }

        // Hotels and car rentals also need a start date and a number of nights / days
        if (vm.NeedsDates)
        {
            if (vm.StartDate == null)
                ModelState.AddModelError(nameof(vm.StartDate), "Please choose a date.");
            else if (vm.StartDate.Value.Date < DateTime.Today)
                ModelState.AddModelError(nameof(vm.StartDate), "The date cannot be in the past.");

            if (vm.Duration == null || vm.Duration < 1)
                ModelState.AddModelError(nameof(vm.Duration), $"Please enter at least 1 {vm.DurationLabel.ToLower().TrimEnd('s')}.");
        }

        if (!ModelState.IsValid) return View(vm);

        // The total is always calculated on the server
        var total = vm.ServiceType == ServiceType.Flight
            ? vm.UnitPrice * vm.Quantity
            : vm.UnitPrice * vm.Duration!.Value * vm.Quantity;

        var booking = new Booking
        {
            UserId = _userManager.GetUserId(User)!,   // link the booking to the signed-in user
            ServiceType = vm.ServiceType,
            Flight = listing.Flight,
            Hotel = listing.Hotel,
            CarRental = listing.Car,
            Quantity = vm.Quantity,
            StartDate = listing.Flight != null ? listing.Flight.DepartureTime : vm.StartDate!.Value.Date,
            Duration = vm.NeedsDates ? vm.Duration : null,
            TotalPrice = total,
            BookedOn = DateTime.Now
        };

        // Reduce the listing's availability
        if (listing.Flight != null) listing.Flight.SeatsAvailable -= vm.Quantity;
        if (listing.Hotel != null) listing.Hotel.RoomsAvailable -= vm.Quantity;
        if (listing.Car != null) listing.Car.CarsAvailable -= vm.Quantity;

        try
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();   // saves the booking and the new availability together
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Booking failed for user {User} ({Service} '{Title}', quantity {Quantity})",
                User.Identity?.Name, vm.ServiceType, vm.Title, vm.Quantity);
            ModelState.AddModelError(string.Empty,
                "Sorry, we couldn't save your booking right now. Nothing was charged. Please try again in a moment.");
            return View(vm);
        }

        _logger.LogInformation("Booking {BookingId} created by {User}: {Service} '{Title}', quantity {Quantity}, total {Total}",
            booking.Id, User.Identity?.Name, vm.ServiceType, vm.Title, vm.Quantity, booking.TotalPrice);

        TempData["Success"] = $"Booking #{booking.Id} confirmed \u2014 {booking.ListingTitle}, " +
                              $"{booking.DateText}, {booking.QuantityText}. Total ${booking.TotalPrice:N2}.";
        return RedirectToAction(nameof(MyBookings));
    }

    // GET: /Bookings/MyBookings  - only the signed-in user's bookings
    public async Task<IActionResult> MyBookings()
    {
        var userId = _userManager.GetUserId(User);

        var bookings = await _context.Bookings.AsNoTracking()
            .Include(b => b.Flight)
            .Include(b => b.Hotel)
            .Include(b => b.CarRental)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookedOn)
            .ToListAsync();

        return View(bookings);
    }

    // ----- helpers -----

    private sealed record Listing(Flight? Flight, Hotel? Hotel, CarRental? Car);

    /// <summary>Loads the listing named in the form and fills in the summary shown on the booking page.</summary>
    private async Task<Listing?> LoadListingAsync(BookingCreateViewModel vm)
    {
        if (vm.FlightId.HasValue)
        {
            var f = await _context.Flights.FirstOrDefaultAsync(x => x.Id == vm.FlightId.Value);
            if (f == null) return null;

            vm.ServiceType = ServiceType.Flight;
            vm.HotelId = null;
            vm.CarRentalId = null;
            vm.Title = $"{f.Airline} {f.FlightNumber}";
            vm.Subtitle = $"{f.Origin} \u2192 {f.Destination}";
            vm.Detail = $"{f.DepartureTime:ddd, MMM d, yyyy HH:mm} \u00B7 {f.StopsText}";
            vm.ImageUrl = f.ImageUrl;
            vm.UnitPrice = f.Price;
            vm.Available = f.SeatsAvailable;
            return new Listing(f, null, null);
        }

        if (vm.HotelId.HasValue)
        {
            var h = await _context.Hotels.FirstOrDefaultAsync(x => x.Id == vm.HotelId.Value);
            if (h == null) return null;

            vm.ServiceType = ServiceType.Hotel;
            vm.CarRentalId = null;
            vm.Title = h.Name;
            vm.Subtitle = $"{h.Location} \u00B7 {h.Address}";
            vm.Detail = h.Stars;
            vm.ImageUrl = h.ImageUrl;
            vm.UnitPrice = h.PricePerNight;
            vm.Available = h.RoomsAvailable;
            return new Listing(null, h, null);
        }

        if (vm.CarRentalId.HasValue)
        {
            var c = await _context.CarRentals.FirstOrDefaultAsync(x => x.Id == vm.CarRentalId.Value);
            if (c == null) return null;

            vm.ServiceType = ServiceType.CarRental;
            vm.Title = c.Name;
            vm.Subtitle = $"{c.CarType} \u00B7 Pickup: {c.PickupLocation}";
            vm.Detail = string.Empty;
            vm.ImageUrl = c.ImageUrl;
            vm.UnitPrice = c.PricePerDay;
            vm.Available = c.CarsAvailable;
            return new Listing(null, null, c);
        }

        return null;
    }

    private IActionResult RedirectToListing(BookingCreateViewModel vm) => vm.ServiceType switch
    {
        ServiceType.Flight => RedirectToAction("Details", "Flights", new { id = vm.FlightId }),
        ServiceType.Hotel => RedirectToAction("Details", "Hotels", new { id = vm.HotelId }),
        _ => RedirectToAction("Details", "CarRentals", new { id = vm.CarRentalId })
    };
}
