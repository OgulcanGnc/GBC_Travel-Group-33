using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GBC_Travel.Models;

public class CarRental
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    [Display(Name = "Rental company")]
    public string Company { get; set; } = string.Empty;

    [Required, StringLength(60)]
    [Display(Name = "Car model")]
    public string Model { get; set; } = string.Empty;

    [Required, StringLength(30)]
    [Display(Name = "Car type")]
    public string CarType { get; set; } = string.Empty;          // e.g. "Compact", "SUV"

    [Required, StringLength(100)]
    [Display(Name = "Pickup location")]
    public string PickupLocation { get; set; } = string.Empty;   // e.g. "Toronto Pearson Airport (YYZ)"

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Price must be greater than zero.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Price per day")]
    public decimal PricePerDay { get; set; }

    [Range(0, 500, ErrorMessage = "Cars available must be between 0 and 500.")]
    [Display(Name = "Cars available")]
    public int CarsAvailable { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(300)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [NotMapped]
    public string Name => $"{Company} {Model}";
}
