using GBC_Travel.Data;
using GBC_Travel.Helpers;
using GBC_Travel.ViewModels;
using GBC_Travel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class HotelsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HotelsController> _logger;

    public HotelsController(ApplicationDbContext context, ILogger<HotelsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: /Hotels  - list of all hotels (same layout as the search results)
    public async Task<IActionResult> Index(HotelSearchViewModel vm)
    {
        ViewData["PageTitle"] = "All Hotels";
        return View("Results", await RunSearchAsync(vm));
    }

    // GET: /Hotels/Search?Location=Toronto&MinStars=3&Rooms=1
    public async Task<IActionResult> Search(HotelSearchViewModel vm)
    {
        ViewData["PageTitle"] = "Hotel Search Results";
        return View("Results", await RunSearchAsync(vm));
    }

    // GET: /Hotels/Details/3
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var hotel = await _context.Hotels.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
        if (hotel == null) return NotFound();

        ViewBag.BackUrl = this.GetBackUrl(Url.Action(nameof(Index))!);
        return View(hotel);
    }

    private async Task<HotelSearchViewModel> RunSearchAsync(HotelSearchViewModel vm)
    {
        vm.Rooms = Math.Clamp(vm.Rooms, 1, 9);

        var query = _context.Hotels.AsNoTracking().AsQueryable();

        // Search parameters
        if (!string.IsNullOrWhiteSpace(vm.Location))
        {
            var location = vm.Location.Trim();
            query = query.Where(h => EF.Functions.ILike(h.Location, $"%{location}%") || EF.Functions.ILike(h.Name, $"%{location}%"));
        }
        if (vm.MinStars.HasValue)
        {
            var stars = vm.MinStars.Value;
            query = query.Where(h => h.StarRating >= stars);
        }

        var rooms = vm.Rooms;
        query = query.Where(h => h.RoomsAvailable >= rooms);

        // Filters
        if (vm.MinPrice.HasValue)
        {
            var min = vm.MinPrice.Value;
            query = query.Where(h => h.PricePerNight >= min);
        }
        if (vm.MaxPrice.HasValue)
        {
            var max = vm.MaxPrice.Value;
            query = query.Where(h => h.PricePerNight <= max);
        }

        // Sorting
        query = vm.Sort switch
        {
            "price_desc" => query.OrderByDescending(h => h.PricePerNight),
            "rating_desc" => query.OrderByDescending(h => h.StarRating).ThenBy(h => h.PricePerNight),
            _ => query.OrderBy(h => h.PricePerNight)   // price_asc (default)
        };

        vm.Results = await query.ToListAsync();
        return vm;
    }

    // ================= Management (Admin only) =================

    // GET: /Hotels/Manage
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manage()
    {
        return View(await _context.Hotels.AsNoTracking().OrderBy(x => x.Name).ToListAsync());
    }

    // GET: /Hotels/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Hotel());

    // POST: /Hotels/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Hotel hotel)
    {
        // Server-side validation (the data annotations on the model)
        if (!ModelState.IsValid) return View(hotel);

        try
        {
            _context.Add(hotel);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not create hotel {Name}", hotel.Name);
            ModelState.AddModelError(string.Empty, "We couldn't save this listing. Please try again.");
            return View(hotel);
        }

        _logger.LogInformation("Hotel {Id} ({Name}) created by {User}", hotel.Id, hotel.Name, User.Identity?.Name);
        TempData["Success"] = $"Hotel \u201C{hotel.Name}\u201D was created.";
        return RedirectToAction(nameof(Manage));
    }

    // GET: /Hotels/Edit/3
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null) return NotFound();

        return View(hotel);
    }

    // POST: /Hotels/Edit/3
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Hotel hotel)
    {
        if (id != hotel.Id) return NotFound();
        if (!ModelState.IsValid) return View(hotel);

        try
        {
            _context.Update(hotel);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await _context.Hotels.AnyAsync(x => x.Id == id)) return NotFound();

            _logger.LogError(ex, "Concurrency error while editing hotel {Id}", id);
            ModelState.AddModelError(string.Empty, "Someone else changed this listing. Please reload the page and try again.");
            return View(hotel);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not edit hotel {Id}", id);
            ModelState.AddModelError(string.Empty, "We couldn't save your changes. Please try again.");
            return View(hotel);
        }

        _logger.LogInformation("Hotel {Id} ({Name}) edited by {User}", id, hotel.Name, User.Identity?.Name);
        TempData["Success"] = $"Hotel \u201C{hotel.Name}\u201D was updated.";
        return RedirectToAction(nameof(Manage));
    }

    // GET: /Hotels/Delete/3  - confirmation page, nothing is removed yet
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var hotel = await _context.Hotels.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (hotel == null) return NotFound();

        ViewBag.HasBookings = await _context.Bookings.AnyAsync(b => b.HotelId == id);
        return View(hotel);
    }

    // POST: /Hotels/Delete/3
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null) return NotFound();

        var name = hotel.Name;

        // Design decision: a listing that already has bookings cannot be deleted (we keep the booking history).
        if (await _context.Bookings.AnyAsync(b => b.HotelId == id))
        {
            _logger.LogWarning("Delete of hotel {Id} ({Name}) blocked because it has bookings", id, name);
            TempData["Error"] = $"\u201C{name}\u201D can't be deleted because travellers have already booked it.";
            return RedirectToAction(nameof(Manage));
        }

        try
        {
            _context.Hotels.Remove(hotel);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not delete hotel {Id}", id);
            TempData["Error"] = "We couldn't delete this listing. Please try again.";
            return RedirectToAction(nameof(Manage));
        }

        _logger.LogInformation("Hotel {Id} ({Name}) deleted by {User}", id, name, User.Identity?.Name);
        TempData["Success"] = $"Hotel \u201C{name}\u201D was deleted.";
        return RedirectToAction(nameof(Manage));
    }
}
