using GBC_Travel.Data;
using GBC_Travel.Helpers;
using GBC_Travel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class HotelsController : Controller
{
    private readonly ApplicationDbContext _context;

    public HotelsController(ApplicationDbContext context) => _context = context;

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
}
