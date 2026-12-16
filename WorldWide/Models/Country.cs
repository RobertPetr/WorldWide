using System.ComponentModel.DataAnnotations;

namespace WorldWide.Models;

public class Country
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(64)]
    public string CountryName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(64)]
    public string CountryLanguage { get; set; } = string.Empty;
    
    public ICollection<City> Cities { get; set; } = new List<City>();
}