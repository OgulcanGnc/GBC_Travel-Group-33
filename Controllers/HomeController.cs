using GBC_Travel.Data;
using GBC_Travel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            FeaturedFlights = await _context.Flights.AsNoTracking()
                .OrderBy(f => f.Price).Take(3).ToListAsync(),
            FeaturedHotels = await _context.Hotels.AsNoTracking()
                .OrderByDescending(h => h.StarRating).ThenBy(h => h.PricePerNight).Take(3).ToListAsync()
        };
        return View(vm);
    }

    public IActionResult Error() => View();
}
