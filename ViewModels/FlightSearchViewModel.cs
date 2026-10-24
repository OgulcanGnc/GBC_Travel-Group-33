using GBC_Travel.Models;

namespace GBC_Travel.ViewModels;

public class FlightSearchViewModel
{
    public string? From { get; set; }
    public string? To { get; set; }
    public DateTime? Date { get; set; }
    public int Passengers { get; set; } = 1;

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<string> Airlines { get; set; } = new();
    
    public string? Sort { get; set; }

    public List<Flight> Results { get; set; } = new();
    public List<string> AllAirlines { get; set; } = new();
}
