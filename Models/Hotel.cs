using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GBC_Travel.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Location { get; set; } = string.Empty;        // city, e.g. "Toronto, ON"

    [Required, StringLength(150)]
    public string Address { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Star rating must be between 1 and 5.")]
    [Display(Name = "Star rating")]
    public int StarRating { get; set; }

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Price must be greater than zero.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Price per night")]
    public decimal PricePerNight { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Rooms available")]
    public int RoomsAvailable { get; set; }

    [StringLength(300)]
    public string Amenities { get; set; } = string.Empty;       // comma separated list

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(300)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }                       // main photo

    [StringLength(1000)]
    [Display(Name = "Gallery image URLs")]
    public string? GalleryUrls { get; set; }                    // extra photos, separated by ';'

    [NotMapped]
    public IEnumerable<string> AmenityList =>
        Amenities.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    // Main photo first, then the gallery photos (computed - not stored in the database)
    [NotMapped]
    public IEnumerable<string> ImageList =>
        new[] { ImageUrl }
            .Concat((GalleryUrls ?? string.Empty).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u!)
            .Distinct();

    [NotMapped]
    public string Stars => new string('★', StarRating) + new string('☆', 5 - StarRating);
}
