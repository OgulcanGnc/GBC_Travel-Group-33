using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GBC_Travel.Models;

public enum ServiceType
{
    Flight = 1,
    Hotel = 2,
    CarRental = 3
}

/// <summary>
/// One booking belongs to one user and to exactly one listing (a flight, a hotel or a car rental).
/// Quantity = passengers / rooms / cars. Duration = nights (hotel) or days (car rental); null for flights.
/// </summary>
public class Booking
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    public ServiceType ServiceType { get; set; }

    public int? FlightId { get; set; }
    public Flight? Flight { get; set; }

    public int? HotelId { get; set; }
    public Hotel? Hotel { get; set; }

    public int? CarRentalId { get; set; }
    public CarRental? CarRental { get; set; }

    [Range(1, 1000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [Display(Name = "Start date")]
    [Column(TypeName = "timestamp without time zone")]
    public DateTime? StartDate { get; set; }

    [Range(1, 365, ErrorMessage = "Duration must be at least 1.")]
    public int? Duration { get; set; }

    [Range(typeof(decimal), "0.01", "10000000", ErrorMessage = "Total price must be greater than zero.")]
    [Column(TypeName = "decimal(12,2)")]
    [Display(Name = "Total price")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Booked on")]
    [Column(TypeName = "timestamp without time zone")]
    public DateTime BookedOn { get; set; }

    // ----- Computed helpers for the My Bookings page (not stored in the database) -----

    private static string Pl(int n, string word) => n == 1 ? $"{n} {word}" : $"{n} {word}s";

    [NotMapped]
    public string ServiceName => ServiceType switch
    {
        ServiceType.Flight => "Flight",
        ServiceType.Hotel => "Hotel",
        _ => "Car Rental"
    };

    [NotMapped]
    public string ListingTitle => ServiceType switch
    {
        ServiceType.Flight => Flight is null ? "Flight" : $"{Flight.Airline} {Flight.FlightNumber} \u00B7 {Flight.Origin} \u2192 {Flight.Destination}",
        ServiceType.Hotel => Hotel?.Name ?? "Hotel",
        _ => CarRental is null ? "Car rental" : $"{CarRental.Model} \u00B7 {CarRental.Company}"
    };

    [NotMapped]
    public string DateText
    {
        get
        {
            var date = StartDate?.ToString("yyyy-MM-dd") ?? "-";
            return ServiceType switch
            {
                ServiceType.Hotel => $"{date} \u00B7 {Pl(Duration ?? 1, "night")}",
                ServiceType.CarRental => $"{date} \u00B7 {Pl(Duration ?? 1, "day")}",
                _ => date
            };
        }
    }

    [NotMapped]
    public string QuantityText => ServiceType switch
    {
        ServiceType.Flight => Pl(Quantity, "passenger"),
        ServiceType.Hotel => Pl(Quantity, "room"),
        _ => Pl(Quantity, "car")
    };

    [NotMapped]
    public string ListingController => ServiceType switch
    {
        ServiceType.Flight => "Flights",
        ServiceType.Hotel => "Hotels",
        _ => "CarRentals"
    };

    [NotMapped]
    public int? ListingId => ServiceType switch
    {
        ServiceType.Flight => FlightId,
        ServiceType.Hotel => HotelId,
        _ => CarRentalId
    };
}
