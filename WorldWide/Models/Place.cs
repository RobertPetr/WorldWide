using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WorldWide.Models;

public class Place
{
    public int Id { get; set; }
    
    [Required]
    public string PlaceName {get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string PlaceDescription {get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string PlaceLocation {get; set; } = string.Empty;
    
    // Foreign key
    [Required]
    public int CityId { get; set; }

    [ValidateNever]
    public City City { get; set; } = null!;
    
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}