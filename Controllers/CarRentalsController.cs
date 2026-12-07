using GBC_Travel.Data;
using GBC_Travel.Helpers;
using GBC_Travel.Models;
using GBC_Travel.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel.Controllers;

public class CarRentalsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CarRentalsController> _logger;

    public CarRentalsController(ApplicationDbContext context, ILogger<CarRentalsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: /CarRentals  - list of all car rentals (same layout as the search results)
    public async Task<IActionResult> Index(CarRentalSearchViewModel vm)
    {
        ViewData["PageTitle"] = "All Car Rentals";
        return View("Results", await RunSearchAsync(vm));
    }

    // GET: /CarRentals/Search?PickupLocation=Toronto&CarType=SUV
    public async Task<IActionResult> Search(CarRentalSearchViewModel vm)
    {
        ViewData["PageTitle"] = "Car Rental Search Results";
        return View("Results", await RunSearchAsync(vm));
    }

    // GET: /CarRentals/Details/3
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var car = await _context.CarRentals.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();

        ViewBag.BackUrl = this.GetBackUrl(Url.Action(nameof(Index))!);
        return View(car);
    }

    private async Task<CarRentalSearchViewModel> RunSearchAsync(CarRentalSearchViewModel vm)
    {
        vm.AllCarTypes = await _context.CarRentals.AsNoTracking()
            .Select(c => c.CarType).Distinct().OrderBy(t => t).ToListAsync();

        var query = _context.CarRentals.AsNoTracking().AsQueryable();

        // Two search parameters: pickup location and car type
        if (!string.IsNullOrWhiteSpace(vm.PickupLocation))
        {
            var location = vm.PickupLocation.Trim();
            query = query.Where(c => EF.Functions.ILike(c.PickupLocation, $"%{location}%"));
        }
        if (!string.IsNullOrWhiteSpace(vm.CarType))
        {
            var type = vm.CarType;
            query = query.Where(c => c.CarType == type);
        }

        vm.Results = await query.OrderBy(c => c.PricePerDay).ToListAsync();
        return vm;
    }

    // ================= Management (Admin only) =================

    // GET: /CarRentals/Manage
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manage()
    {
        return View(await _context.CarRentals.AsNoTracking().OrderBy(x => x.Company).ToListAsync());
    }

    // GET: /CarRentals/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new CarRental());

    // POST: /CarRentals/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CarRental car)
    {
        // Server-side validation (the data annotations on the model)
        if (!ModelState.IsValid) return View(car);

        try
        {
            _context.Add(car);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not create car rental {Name}", car.Name);
            ModelState.AddModelError(string.Empty, "We couldn't save this listing. Please try again.");
            return View(car);
        }

        _logger.LogInformation("Car rental {Id} ({Name}) created by {User}", car.Id, car.Name, User.Identity?.Name);
        TempData["Success"] = $"Car rental \u201C{car.Name}\u201D was created.";
        return RedirectToAction(nameof(Manage));
    }

    // GET: /CarRentals/Edit/3
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var car = await _context.CarRentals.FindAsync(id);
        if (car == null) return NotFound();

        return View(car);
    }

    // POST: /CarRentals/Edit/3
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CarRental car)
    {
        if (id != car.Id) return NotFound();
        if (!ModelState.IsValid) return View(car);

        try
        {
            _context.Update(car);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await _context.CarRentals.AnyAsync(x => x.Id == id)) return NotFound();

            _logger.LogError(ex, "Concurrency error while editing car rental {Id}", id);
            ModelState.AddModelError(string.Empty, "Someone else changed this listing. Please reload the page and try again.");
            return View(car);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not edit car rental {Id}", id);
            ModelState.AddModelError(string.Empty, "We couldn't save your changes. Please try again.");
            return View(car);
        }

        _logger.LogInformation("Car rental {Id} ({Name}) edited by {User}", id, car.Name, User.Identity?.Name);
        TempData["Success"] = $"Car rental \u201C{car.Name}\u201D was updated.";
        return RedirectToAction(nameof(Manage));
    }

    // GET: /CarRentals/Delete/3  - confirmation page, nothing is removed yet
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var car = await _context.CarRentals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (car == null) return NotFound();

        ViewBag.HasBookings = await _context.Bookings.AnyAsync(b => b.CarRentalId == id);
        return View(car);
    }

    // POST: /CarRentals/Delete/3
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var car = await _context.CarRentals.FindAsync(id);
        if (car == null) return NotFound();

        var name = car.Name;

        // Design decision: a listing that already has bookings cannot be deleted (we keep the booking history).
        if (await _context.Bookings.AnyAsync(b => b.CarRentalId == id))
        {
            _logger.LogWarning("Delete of car rental {Id} ({Name}) blocked because it has bookings", id, name);
            TempData["Error"] = $"\u201C{name}\u201D can't be deleted because travellers have already booked it.";
            return RedirectToAction(nameof(Manage));
        }

        try
        {
            _context.CarRentals.Remove(car);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not delete car rental {Id}", id);
            TempData["Error"] = "We couldn't delete this listing. Please try again.";
            return RedirectToAction(nameof(Manage));
        }

        _logger.LogInformation("Car rental {Id} ({Name}) deleted by {User}", id, name, User.Identity?.Name);
        TempData["Success"] = $"Car rental \u201C{name}\u201D was deleted.";
        return RedirectToAction(nameof(Manage));
    }
}
