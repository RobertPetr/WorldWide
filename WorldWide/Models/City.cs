using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WorldWide.Models;

public class City
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(64)]
    public string CityName { get; set; } = string.Empty;
    
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Population must be a positive integer.")]
    public int CityPopulation { get; set; }
    
    // Foreign key
    [Required(ErrorMessage = "Orasesle apartin unei tari")]
    public int CountryId { get; set; }

    // Navigation property
    [ValidateNever]
    public Country Country { get; set; } = null!;
    
    public ICollection<Place> Places { get; set; } = new List<Place>();
}