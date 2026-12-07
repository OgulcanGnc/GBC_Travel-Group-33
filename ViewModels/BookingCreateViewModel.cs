using System.ComponentModel.DataAnnotations;
using GBC_Travel.Models;

namespace GBC_Travel.ViewModels;

/// <summary>
/// The booking form. Only StartDate, Duration and Quantity (and the listing id) are posted;
/// everything else is read from the database again on the server.
/// </summary>
public class BookingCreateViewModel
{
    public ServiceType ServiceType { get; set; }
    public int? FlightId { get; set; }
    public int? HotelId { get; set; }
    public int? CarRentalId { get; set; }

    // ----- Fields the traveller fills in -----
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime? StartDate { get; set; }

    [Range(1, 365, ErrorMessage = "Please enter 1 or more.")]
    public int? Duration { get; set; }

    [Range(1, 1000, ErrorMessage = "Please enter at least 1.")]
    public int Quantity { get; set; } = 1;

    // ----- Listing summary (display only, filled in by the controller) -----
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Available { get; set; }

    public bool NeedsDates => ServiceType != ServiceType.Flight;

    public string PageTitle => ServiceType switch
    {
        ServiceType.Flight => "Book Your Flight",
        ServiceType.Hotel => "Book Your Stay",
        _ => "Book Your Car"
    };

    public string UnitLabel => ServiceType switch
    {
        ServiceType.Flight => "/ person",
        ServiceType.Hotel => "/ night",
        _ => "/ day"
    };

    public string AvailableLabel => ServiceType switch
    {
        ServiceType.Flight => "Seats available",
        ServiceType.Hotel => "Rooms available",
        _ => "Cars available"
    };

    public string StartLabel => ServiceType == ServiceType.Hotel ? "Check-in date" : "Pickup date";
    public string DurationLabel => ServiceType == ServiceType.Hotel ? "Nights" : "Days";

    public string QuantityLabel => ServiceType switch
    {
        ServiceType.Flight => "Passengers",
        ServiceType.Hotel => "Rooms",
        _ => "Cars"
    };

    /// <summary>Plural noun used in the "only N available" message.</summary>
    public string QuantityNoun => ServiceType switch
    {
        ServiceType.Flight => "seats",
        ServiceType.Hotel => "rooms",
        _ => "cars"
    };
}
