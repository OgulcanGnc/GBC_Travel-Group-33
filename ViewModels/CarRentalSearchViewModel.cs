using GBC_Travel.Models;

namespace GBC_Travel.ViewModels;

public class CarRentalSearchViewModel
{
    public string? PickupLocation { get; set; }
    public string? CarType { get; set; }

    public List<CarRental> Results { get; set; } = new();
    public List<string> AllCarTypes { get; set; } = new();
}
