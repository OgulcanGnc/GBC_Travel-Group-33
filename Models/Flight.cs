using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GBC_Travel.Models;

public class Flight : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Airline { get; set; } = string.Empty;

    [Required, StringLength(10)]
    [Display(Name = "Flight number")]
    public string FlightNumber { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Origin { get; set; } = string.Empty;          // e.g. "Toronto (YYZ)"

    [Required, StringLength(60)]
    public string Destination { get; set; } = string.Empty;     // e.g. "Vancouver (YVR)"

    [Display(Name = "Departure")]
    [Column(TypeName = "timestamp without time zone")]
    public DateTime DepartureTime { get; set; }

    [Display(Name = "Arrival")]
    [Column(TypeName = "timestamp without time zone")]
    public DateTime ArrivalTime { get; set; }

    [Range(0, 5)]
    public int Stops { get; set; }

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Price must be greater than zero.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Seats available")]
    public int SeatsAvailable { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(300)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    // Computed helper - not stored in the database
    [NotMapped]
    public string StopsText => Stops == 0 ? "Nonstop" : Stops == 1 ? "1 stop" : $"{Stops} stops";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ArrivalTime <= DepartureTime)
        {
            yield return new ValidationResult("Arrival must be after departure.", new[] { nameof(ArrivalTime) });
        }
    }
}
