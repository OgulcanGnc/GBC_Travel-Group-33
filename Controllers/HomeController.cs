using System.Diagnostics;
using GBC_Travel.Data;
using GBC_Travel.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            FeaturedFlights = await _context.Flights.AsNoTracking()
                .OrderBy(f => f.Price).Take(3).ToListAsync(),
            FeaturedHotels = await _context.Hotels.AsNoTracking()
                .OrderByDescending(h => h.StarRating).ThenBy(h => h.PricePerNight).Take(3).ToListAsync(),
            FeaturedCars = await _context.CarRentals.AsNoTracking()
                .OrderBy(c => c.PricePerDay).Take(3).ToListAsync()
        };
        return View(vm);
    }

    // General error page (UseExceptionHandler("/Home/Error") in Program.cs)
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (feature?.Error != null)
        {
            _logger.LogError(feature.Error, "Unhandled exception at {Path}", feature.Path);
        }

        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }

    // Status code pages (UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}") in Program.cs)
    public IActionResult HttpStatus(int code)
    {
        if (code == 404) return View("NotFound");

        ViewData["Code"] = code;
        ViewData["RequestId"] = HttpContext.TraceIdentifier;
        return View("Error");
    }
}
