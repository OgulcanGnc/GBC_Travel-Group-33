using GBC_Travel.Models;

namespace GBC_Travel.ViewModels;

public class HomeViewModel
{
    public List<Flight> FeaturedFlights { get; set; } = new();
    public List<Hotel> FeaturedHotels { get; set; } = new();
    public List<CarRental> FeaturedCars { get; set; } = new();
}
