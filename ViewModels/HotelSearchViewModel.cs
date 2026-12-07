using GBC_Travel.Models;

namespace GBC_Travel.ViewModels;

public class HotelSearchViewModel
{
    public string? Location { get; set; }
    public int? MinStars { get; set; }
    public int Rooms { get; set; } = 1;

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public string? Sort { get; set; }

    public List<Hotel> Results { get; set; } = new();
}
