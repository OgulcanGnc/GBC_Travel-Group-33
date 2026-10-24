using GBC_Travel.Data;
using GBC_Travel.Helpers;
using GBC_Travel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class FlightsController : Controller
{
    private readonly ApplicationDbContext _context;

    public FlightsController(ApplicationDbContext context) => _context = context;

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
}
