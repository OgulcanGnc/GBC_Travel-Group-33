using GBC_Travel.Data;
using GBC_Travel.Helpers;
using GBC_Travel.ViewModels;
using GBC_Travel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class FlightsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FlightsController> _logger;

    public FlightsController(ApplicationDbContext context, ILogger<FlightsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: /Flights  - list of all flights (same layout as the search results)
    public async Task<IActionResult> Index(FlightSearchViewModel vm)
    {
        ViewData["PageTitle"] = "All Flights";
        return View("Results", await RunSearchAsync(vm));
    }

    // GET: /Flights/Search?From=YYZ&To=YVR&Date=2026-11-02&Passengers=1
    public async Task<IActionResult> Search(FlightSearchViewModel vm)
    {
        ViewData["PageTitle"] = "Flight Search Results";
        return View("Results", await RunSearchAsync(vm));
    }

    // GET: /Flights/Details/3
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var flight = await _context.Flights.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
        if (flight == null) return NotFound();

        ViewBag.BackUrl = this.GetBackUrl(Url.Action(nameof(Index))!);
        return View(flight);
    }

    private async Task<FlightSearchViewModel> RunSearchAsync(FlightSearchViewModel vm)
    {
        vm.Passengers = Math.Clamp(vm.Passengers, 1, 9);

        // Every airline becomes a filter checkbox
        vm.AllAirlines = await _context.Flights.AsNoTracking()
            .Select(f => f.Airline).Distinct().OrderBy(a => a).ToListAsync();

        var query = _context.Flights.AsNoTracking().AsQueryable();

        // Search parameters
        if (!string.IsNullOrWhiteSpace(vm.From))
        {
            var from = vm.From.Trim();
            query = query.Where(f => EF.Functions.ILike(f.Origin, $"%{from}%"));
        }
        if (!string.IsNullOrWhiteSpace(vm.To))
        {
            var to = vm.To.Trim();
            query = query.Where(f => EF.Functions.ILike(f.Destination, $"%{to}%"));
        }
        if (vm.Date.HasValue)
        {
            var day = vm.Date.Value.Date;
            var nextDay = day.AddDays(1);
            query = query.Where(f => f.DepartureTime >= day && f.DepartureTime < nextDay);
        }

        var passengers = vm.Passengers;
        query = query.Where(f => f.SeatsAvailable >= passengers);

        // Filters
        if (vm.MinPrice.HasValue)
        {
            var min = vm.MinPrice.Value;
            query = query.Where(f => f.Price >= min);
        }
        if (vm.MaxPrice.HasValue)
        {
            var max = vm.MaxPrice.Value;
            query = query.Where(f => f.Price <= max);
        }
        if (vm.Airlines.Count > 0)
        {
            var airlines = vm.Airlines;
            query = query.Where(f => airlines.Contains(f.Airline));
        }

        // Sorting
        query = vm.Sort switch
        {
            "price_desc" => query.OrderByDescending(f => f.Price),
            "depart" => query.OrderBy(f => f.DepartureTime),
            _ => query.OrderBy(f => f.Price)   // price_asc (default)
        };

        vm.Results = await query.ToListAsync();
        return vm;
    }

    // ================= Management (Admin only) =================

    // GET: /Flights/Manage
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manage()
    {
        return View(await _context.Flights.AsNoTracking().OrderBy(x => x.DepartureTime).ToListAsync());
    }

    // GET: /Flights/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        var departure = DateTime.Today.AddDays(7).AddHours(8);
        return View(new Flight { DepartureTime = departure, ArrivalTime = departure.AddHours(3) });
    }
    // POST: /Flights/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Flight flight)
    {
        // Server-side validation (the data annotations on the model)
        if (!ModelState.IsValid) return View(flight);

        try
        {
            _context.Add(flight);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not create flight {Name}", $"{flight.Airline} {flight.FlightNumber}");
            ModelState.AddModelError(string.Empty, "We couldn't save this listing. Please try again.");
            return View(flight);
        }

        _logger.LogInformation("Flight {Id} ({Name}) created by {User}", flight.Id, $"{flight.Airline} {flight.FlightNumber}", User.Identity?.Name);
        TempData["Success"] = $"Flight \u201C{$"{flight.Airline} {flight.FlightNumber}"}\u201D was created.";
        return RedirectToAction(nameof(Manage));
    }

    // GET: /Flights/Edit/3
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var flight = await _context.Flights.FindAsync(id);
        if (flight == null) return NotFound();

        return View(flight);
    }

    // POST: /Flights/Edit/3
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Flight flight)
    {
        if (id != flight.Id) return NotFound();
        if (!ModelState.IsValid) return View(flight);

        try
        {
            _context.Update(flight);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await _context.Flights.AnyAsync(x => x.Id == id)) return NotFound();

            _logger.LogError(ex, "Concurrency error while editing flight {Id}", id);
            ModelState.AddModelError(string.Empty, "Someone else changed this listing. Please reload the page and try again.");
            return View(flight);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not edit flight {Id}", id);
            ModelState.AddModelError(string.Empty, "We couldn't save your changes. Please try again.");
            return View(flight);
        }

        _logger.LogInformation("Flight {Id} ({Name}) edited by {User}", id, $"{flight.Airline} {flight.FlightNumber}", User.Identity?.Name);
        TempData["Success"] = $"Flight \u201C{$"{flight.Airline} {flight.FlightNumber}"}\u201D was updated.";
        return RedirectToAction(nameof(Manage));
    }

    // GET: /Flights/Delete/3  - confirmation page, nothing is removed yet
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var flight = await _context.Flights.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (flight == null) return NotFound();

        ViewBag.HasBookings = await _context.Bookings.AnyAsync(b => b.FlightId == id);
        return View(flight);
    }

    // POST: /Flights/Delete/3
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight == null) return NotFound();

        var name = $"{flight.Airline} {flight.FlightNumber}";

        // Design decision: a listing that already has bookings cannot be deleted (we keep the booking history).
        if (await _context.Bookings.AnyAsync(b => b.FlightId == id))
        {
            _logger.LogWarning("Delete of flight {Id} ({Name}) blocked because it has bookings", id, name);
            TempData["Error"] = $"\u201C{name}\u201D can't be deleted because travellers have already booked it.";
            return RedirectToAction(nameof(Manage));
        }

        try
        {
            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not delete flight {Id}", id);
            TempData["Error"] = "We couldn't delete this listing. Please try again.";
            return RedirectToAction(nameof(Manage));
        }

        _logger.LogInformation("Flight {Id} ({Name}) deleted by {User}", id, name, User.Identity?.Name);
        TempData["Success"] = $"Flight \u201C{name}\u201D was deleted.";
        return RedirectToAction(nameof(Manage));
    }
}
